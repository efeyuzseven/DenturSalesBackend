

using D1Tech.Dentur.Shared.Exceptions;
using D1Tech.Dentur.Shared.Services;
using D1Tech.Core.Entities.Abstracts;
using D1Tech.Core.Entities.Concretes;
using D1Tech.Dentur.Entities.Concretes;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace D1Tech.Dentur.Data
{
    public class AppDbContext : IdentityDbContext<UserApp, UserAppRole, string>
    {
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public new DbSet<UserApp> Users { get; set; }
        public DbSet<Ability> Abilities { get; set; }
      



        public object InfoSections { get; internal set; }

        private readonly ISharedIdentityService _sharedIdentityService;

        public AppDbContext(DbContextOptions<AppDbContext> options, ISharedIdentityService sharedIdentityService) : base(options)
        {
            _sharedIdentityService = sharedIdentityService;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<UserApp>().ToTable("AspNetUsers");

            builder.ApplyConfigurationsFromAssembly(GetType().Assembly);

            builder.Entity<UserApp>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<UserApp>("UserApp");

            // Configure self-referencing relationships for UserApp
            builder.Entity<UserApp>()
                .HasOne(u => u.CreatedUser)
                .WithMany(u => u.CreatedUsers)
                .HasForeignKey(u => u.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<UserApp>()
                .HasOne(u => u.ModifiedUser)
                .WithMany(u => u.ModifiedUsers)
                .HasForeignKey(u => u.ModifiedBy)
                .OnDelete(DeleteBehavior.Restrict);

        }




        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                OnSaveChanges();

                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is PostgresException pgException && pgException.SqlState == "23505")
                {
                    throw new ExistsRecordException();
                }
                throw;
            }
        }

        public override int SaveChanges()
        {
            try
            {
                OnSaveChanges();

                return base.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is PostgresException pgException && pgException.SqlState == "23505")
                {
                    throw new ExistsRecordException();
                }
                throw;
            }
        }

        private void OnSaveChanges()
        {
            var datas = ChangeTracker.Entries<IEntity>();

            foreach (var data in datas)
            {
                if (data.Entity is UserRefreshToken) continue;

                switch (data.State)
                {
                    case EntityState.Added:
                        data.Entity.CreatedDate = DateTime.UtcNow;
                        data.Entity.CreatedBy = _sharedIdentityService.GetUserId;
                        data.Entity.ModifiedDate = DateTime.UtcNow;
                        data.Entity.ModifiedBy = _sharedIdentityService.GetUserId;
                        break;
                    case EntityState.Modified:
                        data.Entity.ModifiedDate = DateTime.UtcNow;
                        data.Entity.ModifiedBy = _sharedIdentityService.GetUserId;
                        break;
                    case EntityState.Deleted:
                        if (data.Entity.ForceDelete) break;

                        data.State = EntityState.Modified;
                        data.Entity.IsDeleted = true;
                        data.Entity.ModifiedDate = DateTime.UtcNow;
                        data.Entity.ModifiedBy = _sharedIdentityService.GetUserId;
                        break;
                    default:
                        break;
                }
            }
        }
    }
}

