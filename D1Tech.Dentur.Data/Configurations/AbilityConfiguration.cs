using D1Tech.Dentur.Entities.Concretes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D1Tech.Dentur.Data.Configurations
{
    public class AbilityConfiguration : IEntityTypeConfiguration<Ability>
    {
        public void Configure(EntityTypeBuilder<Ability> builder)
        {
            // Varsayılan değerler
            builder.Property(x => x.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(x => x.ModifiedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            // Eşsiz indeks
            builder.HasIndex(x => x.Name)
                .IsUnique();

            // Eğer CreatedBy ve ModifiedBy alanları User entity'si ile ilişkilendirilecekse (opsiyonel):
            // builder.HasOne(x => x.CreatedUser).WithMany(x => x.CreatedAbilities).HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.NoAction);
            // builder.HasOne(x => x.ModifiedUser).WithMany(x => x.ModifiedAbilities).HasForeignKey(x => x.ModifiedBy).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
