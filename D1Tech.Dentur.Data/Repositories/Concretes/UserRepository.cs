using D1Tech.Dentur.Data.Repositories.Abstracts;
using D1Tech.Core.Entities.Concretes;
using D1Tech.Dentur.Entities.DTOs.Role;
using Microsoft.EntityFrameworkCore;
using D1Tech.Dentur.Entities.Concretes;

namespace D1Tech.Dentur.Data.Repositories.Concretes
{
    public class UserRepository : GenericRepository<UserApp, string>,IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<UserAppRole>> GetAllRolesAsync()
        {
            // Get all roles from the database context
            var roles = await _context.Roles
                .Where(r => !r.NormalizedName.Equals("AGENCY") && !r.NormalizedName.Equals("USER"))
                .ToListAsync();
            return roles;
        }
    }
}
