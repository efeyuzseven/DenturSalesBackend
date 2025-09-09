using Asp.Versioning;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using D1Tech.Dentur.API.Modules;
using D1Tech.Dentur.Data;
using D1Tech.Dentur.Data.SeedData;
using D1Tech.Dentur.Shared.Configurations;
using D1Tech.Dentur.Shared.Extensions;
using D1Tech.Dentur.Entities.Concretes;
using D1Tech.Core.Configurations;
using D1Tech.Core.Entities.Concretes;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text.Json.Serialization;
using DotNetEnv;
using D1Tech.Dentur.Data.Repositories.Abstracts;
using D1Tech.Dentur.Data.Repositories.Concretes;
using D1Tech.Dentur.Service.Services.Abstracts;
using D1Tech.Dentur.Service.Services.Concretes;

var builder = WebApplication.CreateBuilder(args);

Env.Load();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins(new string[] {
            "https://rezervasyon.denturgrup.com.tr/",
            "https://ada.denturgrup.com.tr/",
            "https://sunset.denturgrup.com.tr/",
            "https://37.148.211.162",
            "https://localhost:5200",  // Reservation Frontend
            "https://localhost:5201",  // Supply Frontend
            "https://localhost:5202",  // Sales Frontend
            "https://stoktakip.denturgrup.com.tr",
        })
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });
});

// DI Register
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new ServiceModule());
});

builder.Services.AddHttpContextAccessor();

// HttpClient for reservation system callbacks
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("ReservationSystem", client =>
{
    client.BaseAddress = new Uri("https://localhost:7058");
    // Development ortamında SSL sertifika hatalarını yoksay
    client.Timeout = TimeSpan.FromSeconds(30);
}).ConfigurePrimaryHttpMessageHandler(() =>
{
    return new HttpClientHandler()
    {
        ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
    };
});

// Add Loging Mechanism
builder.Services.AddSerilog();
var log = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .WriteTo.Map(
                    evt => evt.Level, (level, wt) => wt.File(
                                        path: $@"Logs\{level}\Log-{level}-.txt",
                                        rollingInterval: RollingInterval.Hour,
                                        outputTemplate: "[{Timestamp:o} {Level:u3}] [{ClientIp}] [{UserName}]{NewLine}({SourceContext}){NewLine}{Message}{NewLine}{Exception}")
                )
                .WriteTo.Console(
                        outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message}{NewLine}in method {Method} at {FilePath}:{LineNumber}{NewLine}{Exception}{NewLine}")
                .CreateBootstrapLogger();
builder.Host.UseSerilog();
Log.Logger = log;

// Add DBContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
    options.UseNpgsql(connectionString, sqlOptions =>
    {
        sqlOptions.MigrationsAssembly("D1Tech.Dentur.Data");
    });

    AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

});

// Add Identity information
builder.Services.AddIdentity<UserApp, UserAppRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddUserManager<UserManager<UserApp>>()
.AddDefaultTokenProviders();

// Define token information
builder.Services.Configure<CustomTokenOption>(builder.Configuration.GetSection("TokenOptions"));
var tokenOptions = builder.Configuration.GetSection("TokenOptions").Get<CustomTokenOption>();
builder.Services.Configure<List<Client>>(builder.Configuration.GetSection("Clients"));
builder.Services.AddCustomTokenAuth(tokenOptions);

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddApiVersioning(opt =>
{
    opt.DefaultApiVersion = new ApiVersion(1, 0);
    opt.AssumeDefaultVersionWhenUnspecified = true;
    opt.ReportApiVersions = true;
});

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

builder.Services.UseCustomValidationResponse();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>

{

    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });
    c.EnableAnnotations();
    c.AddSecurityDefinition("DenturSupplyJwt", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Cookie,
        Name = "DenturSalesJwt",
        Description = "JWT Authorization cookie using the Bearer scheme. Example: \"DenturSalesJwt: {token}\"",
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "DenturSalesJwt"
                }
            },
            new string[] { }
        }
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddHttpClient();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();

        await UserSeedData.Initialize(services, context);

        await AbilitySeedData.Initialize(services, context);


        logger.LogInformation("Database migration and seeding completed successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred during database migration or seeding.");
    }
}

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();
app.UseCustomException(app.Services.GetRequiredService<ILoggerFactory>());
//app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseCors("AllowSpecificOrigin");

app.UseAuthentication();

app.UseAuthorization();

app.UseUserLogContext();

app.MapControllers();

try
{
    app.Run();
    Log.Information("Dentur Portal uygulamas� ba�lat�ld�");

}
catch (Exception ex)
{
    Log.Fatal(ex, "Dentur Portal uygulamas� do�ru ba�lat�lamad�.");
}
finally
{
    Log.CloseAndFlush();
}
