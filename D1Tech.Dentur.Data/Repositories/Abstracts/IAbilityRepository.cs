using D1Tech.Dentur.Entities.Concretes;
using D1Tech.Core.Repositories;

namespace D1Tech.Dentur.Data.Repositories.Abstracts
{
    public interface IAbilityRepository : IGenericRepository<Ability, int>
    {
        Task<Ability> GetByNameAsync(string abilityName);
    }
}
