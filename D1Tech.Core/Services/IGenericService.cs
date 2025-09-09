using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Core.Entities.Abstracts;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace D1Tech.Core.Services
{
    public interface IGenericService<TEntity, TDto, TIdentification>
        where TEntity : class, IEntity, new()
        where TDto : class, IDTO, new()
    {
  
        Task<Response<TDto>> GetByIdAsync(TIdentification id);

        Task<Response<IEnumerable<TDto>>> GetAllAsync();

        Task<Response<IEnumerable<TDto>>> Where(Expression<Func<TEntity, bool>> predicate);

        Task<Response<TDto>> AddAsync<TAdd>(TAdd dto) where TAdd : IDTO, new();

        Task<Response<NoDataDto>> RemoveAsync(TIdentification id);

        Task<Response<NoDataDto>> UpdateAsync<TUpdate>(TUpdate dto, TIdentification id) where TUpdate : IDTO, new();

    }
}
