using D1_Tech.Core.Utilities.PagesList;
using D1Tech.Dentur.Entities.Concretes;
using D1Tech.Dentur.Entities.DTOs.Ability;
using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Core.Services;

namespace D1Tech.Dentur.Service.Services.Abstracts
{
    public interface IAbilityService : IGenericService<Ability, AbilityDto, int>
    {
        Task<Response<IPagedList<AbilityDto>>> GetAllPagedAsync(AbilitySearchDto searchDto, int pageNumber, int pageSize);

        Task<Response<AbilityDto>> GetByIdAsync(int id);

        Task<Response<AbilityDto>> AddAsync(CreateAbilityDto ability);

        Task<Response<AbilityDto>> UpdateAsync(int id, UpdateAbilityDto ability);

        Task<Response<NoDataDto>> RemoveAsync(int id);
        Task AddAbilityToStaffAsync(string staffId, string abilityName);
        Task RemoveAbilityFromStaffAsync(string staffId, string abilityName);
    }
}
