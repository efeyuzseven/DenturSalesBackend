using D1_Tech.Core.Utilities.FilterUtility;
using D1_Tech.Core.Utilities.PagesList;
using D1Tech.Core.Entities.Abstracts;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace D1Tech.Core.Repositories
{
    public interface IGenericRepository<TEntity, TIdentification> where TEntity: class, IEntity, new()
    {
        List<TEntity> BulkUpdate(List<TEntity> entity);
        List<TEntity> BulkInsert(List<TEntity> entity);
        Task<List<TEntity>> BulkInsertAsync(List<TEntity> entities);

        void BulkRemove(List<TEntity> entities);

        Task<TEntity> GetFirst(
           Expression<Func<TEntity, bool>> predicate = null,
           Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
           Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
           bool enableTracking = true,
           bool ignoreQueryFilters = false);

        Task<List<TEntity>> GetAll(
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false);

        IQueryable<TResult> GetAllSelect<TResult>(
            Expression<Func<TEntity, TResult>> selector,
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false
        );


        Task<IPagedList<TEntity>> GetAllPagedAsync(
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false,
            int pageNumber = 0,
            int pageSize = 20
        );
        Task<IQueryable<TResult>> GetAllFilteredSelectAsync<TResult>(
     Expression<Func<TEntity, TResult>> selector,
     Expression<Func<TEntity, bool>> predicate = null,
     Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
     Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
     bool enableTracking = true,
     bool ignoreQueryFilters = false
 );
        Task<IPagedList<TResult>> GetAllPagedSelectAsync<TResult>(
            Expression<Func<TEntity, TResult>> selector,
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false,
            int pageNumber = 1,
            int pageSize = 20
        );

        Task<IPagedList<TResult>> GetAllFilteredPagedSelectAsync<TResult>(
            InputModel inputModel,
            Expression<Func<TEntity, TResult>> selector,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false
        );

        Task<TEntity> GetByIdAsync(TIdentification id, bool trackChanges = false);

        Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate = null);


        IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate = null, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null);

        Task AddAsync(TEntity entity);

        void Remove(TEntity entity);

        TEntity Update(TEntity entity, bool ignoreQueryFilters = false);


        public Task<int> Count(
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool ignoreQueryFilters = false);

        public Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool ignoreQueryFilters = false);
    }
}
