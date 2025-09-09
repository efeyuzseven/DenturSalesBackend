using D1Tech.Dentur.Entities.Concretes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D1Tech.Dentur.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<UserAppRole>
    {
        public void Configure(EntityTypeBuilder<UserAppRole> builder)
        {

        }
    }
}
