using D1Tech.Dentur.Entities.Concretes;
using D1Tech.Dentur.Data.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace D1Tech.Dentur.Data.Repositories.Concretes
{
    public class AbilityRepository : GenericRepository<Ability, int>, IAbilityRepository
    {
        private readonly AppDbContext _context;
        public AbilityRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Ability> GetByNameAsync(string abilityName)
        {
            return await _context.Abilities.FirstOrDefaultAsync(a => a.Name == abilityName);
        }
    }
}
