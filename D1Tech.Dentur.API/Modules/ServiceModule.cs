using Autofac;
using D1Tech.Dentur.Data;
using D1Tech.Dentur.Data.Repositories;
using D1Tech.Dentur.Service;
using D1Tech.Dentur.Service.Services;
using D1Tech.Dentur.Service.Services.Concretes;
using D1Tech.Dentur.Shared.Services;
using D1Tech.Core.Repositories;
using D1Tech.Core.Services;
using D1Tech.Core.UnitOfWork;
using System.Reflection;
using Module = Autofac.Module;
namespace D1Tech.Dentur.API.Modules
{
    public class ServiceModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterGeneric(typeof(GenericRepository<,>)).As(typeof(IGenericRepository<,>)).InstancePerLifetimeScope();
            builder.RegisterGeneric(typeof(GenericService<,,>)).As(typeof(IGenericService<,,>)).InstancePerLifetimeScope();
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();
            builder.RegisterType<SharedIdentityService>().As<ISharedIdentityService>().InstancePerLifetimeScope();
            builder.RegisterType<AuthenticationService>().As<IAuthenticationService>().InstancePerLifetimeScope();
            builder.RegisterType<TokenService>().As<ITokenService>().InstancePerLifetimeScope();
            builder.RegisterType<UserService>().As<IUserService>().InstancePerLifetimeScope();
            builder.RegisterType<RoleService>().As<IUserRoleService>().InstancePerLifetimeScope();

            var apiAssembly = Assembly.GetExecutingAssembly();
            var repoAssembly = Assembly.GetAssembly(typeof(AppDbContext));
            var servicesAssembly = Assembly.GetAssembly(typeof(DtoMapper));

            if (apiAssembly == null || repoAssembly == null || servicesAssembly == null)
            {
                throw new ArgumentNullException("Assemblies for registering types cannot be null.");
            }

            builder
                .RegisterAssemblyTypes(apiAssembly, repoAssembly, servicesAssembly)
                .Where(x => x.Name.EndsWith("Repository"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            builder
                .RegisterAssemblyTypes(apiAssembly, repoAssembly, servicesAssembly)
                .Where(x => x.Name.EndsWith("Service"))
                .AsImplementedInterfaces().InstancePerLifetimeScope();
        }
    }
}
