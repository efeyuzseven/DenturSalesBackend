using D1Tech.Dentur.Entities.Concretes;
using D1Tech.Core.Entities.Concretes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace D1Tech.Dentur.Data.SeedData
{
    public class UserSeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, AppDbContext context)
        {
            string[] roles = { "Admin", "Sales" };

            foreach (string role in roles)
            {
                if (!await context.Roles.AnyAsync(x => x.Name == role))
                    await CreateRole(serviceProvider, role);
            }

            if (!await context.Users.AnyAsync(x => x.UserName == "Admin"))
            {
                UserApp admin = new UserApp
                {
                    FirstName = "Admin",
                    LastName = "Admin",
                    UserName = "Admin",
                    Email = "admin@dentursales.com",
                    PhoneNumber = "1111111111",
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                };

                await CreateUser(serviceProvider, admin, "Admin123!");
                await AssignRole(serviceProvider, admin.Email, new string[] {"Admin" });
            }

            if (!await context.Users.AnyAsync(x => x.UserName == "Sales"))
            {
                UserApp sales = new UserApp
                {
                    FirstName = "Sales",
                    LastName = "User",
                    UserName = "Sales",
                    Email = "sales@dentursales.com",
                    PhoneNumber = "2222222222",
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                };

                await CreateUser(serviceProvider, sales, "Sales123!");
                await AssignRole(serviceProvider, sales.Email, new string[] { "Sales" });
            }


            

        }

        public static async Task<IdentityResult> CreateUser<TUser>(IServiceProvider services, TUser user, string password)
        where TUser : UserApp
        {
            UserManager<TUser> userManager = services.GetRequiredService<UserManager<TUser>>();
            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                Console.WriteLine($"Kullanıcı oluşturulamadı: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            return result;
        }


        public static async Task<IdentityResult> AssignRole(IServiceProvider service, string email, string[] roles)
        {
            UserManager<UserApp> userManager = service.GetRequiredService<UserManager<UserApp>>();
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                // Log the error or throw a custom exception
                Console.WriteLine($"User with email {email} not found.");
                return IdentityResult.Failed(new IdentityError { Description = $"User with email {email} not found." });
            }

            return await userManager.AddToRolesAsync(user, roles);
        }

        public static async Task<IdentityResult> CreateRole(IServiceProvider service, string role)
        {
            RoleManager<UserAppRole> roleManager = service.GetRequiredService<RoleManager<UserAppRole>>();
            return await roleManager.CreateAsync(new UserAppRole { Name = role });
        }
    }
}
