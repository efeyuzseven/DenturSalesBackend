using D1_Tech.Core.Utilities.FilterUtility;
using D1_Tech.Core.Utilities.PagesList;
using D1Tech.Core.Entities.Abstracts;
using D1Tech.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace D1Tech.Dentur.Data.Repositories
{
    public class GenericRepository<TEntity, TIdentification> : IGenericRepository<TEntity, TIdentification> where TEntity : class, IEntity, new()
    {
        private readonly DbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task<TEntity> GetFirst(
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false)
        {

            IQueryable<TEntity> query = _dbSet;
            if (!enableTracking) query.AsNoTracking();
            if (include != null) query = include(query);
            if (predicate != null) query = query.Where(predicate);
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();
            return orderBy != null
                ? await orderBy(query).FirstOrDefaultAsync()
                : await query.FirstOrDefaultAsync();
        }

        public async Task<List<TEntity>> GetAll(
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false)
        {
            IQueryable<TEntity> query = _dbSet;
            if (!enableTracking) query.AsNoTracking();
            if (include != null) query = include(query);
            if (predicate != null) query = query.Where(predicate);
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();
            return orderBy != null
                ? await orderBy(query).ToListAsync() : await query.ToListAsync();
        }

        public IQueryable<TResult> GetAllSelect<TResult>(
            Expression<Func<TEntity, TResult>> selector,
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false)
        {

            IQueryable<TEntity> query = _dbSet;
            if (!enableTracking) query.AsNoTracking();
            if (include != null) query = include(query);
            if (predicate != null) query = query.Where(predicate);
            //if (selector != null) query = (IQueryable<TEntity>) query.Select(selector).AsQueryable();
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();
            if (orderBy != null) query = orderBy(query);

            var list = new List<TResult>();
            return selector != null
                ? query.Select(selector)
                : list.AsQueryable();
        }

        public async Task<IPagedList<TEntity>> GetAllPagedAsync(
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false,
            int pageNumber = 0,
            int pageSize = 20)
        {
            IQueryable<TEntity> query = _dbSet;
            if (!enableTracking) query.AsNoTracking();
            if (include != null) query = include(query);
            if (predicate != null) query = query.Where(predicate);
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();
            return orderBy != null
                ? await orderBy(query).ToPagedListAsync(pageSize, pageNumber)
                : await query.ToPagedListAsync(pageSize, pageNumber);
        }
 
        public async Task<IPagedList<TResult>> GetAllPagedSelectAsync<TResult>(
            Expression<Func<TEntity, TResult>> selector,
            Expression<Func<TEntity, bool>> predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool enableTracking = true,
            bool ignoreQueryFilters = false,
            int pageNumber = 1, int pageSize = 20)
        {
            IQueryable<TEntity> query = _dbSet;
            if (!enableTracking) query.AsNoTracking();
            if (include != null) query = include(query);
            if (predicate != null) query = query.Where(predicate);
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();
            if (orderBy != null) query = orderBy(query);
            return await query.ToPagedListAsync(pageSize, pageNumber, selector);
        }
        public async Task<IQueryable<TResult>> GetAllFilteredSelectAsync<TResult>(
        Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, bool>> predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
        bool enableTracking = true,
        bool ignoreQueryFilters = false)
        {
            IQueryable<TEntity> query = _dbSet;
            if (!enableTracking) query.AsNoTracking();
            if (include != null) query = include(query);
            if (predicate != null) query = query.Where(predicate);
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();
            if (orderBy != null) query = orderBy(query);
            var list = new List<TResult>();
            return selector != null
            ? query.Select(selector)
            : list.AsQueryable();
        }
        public async Task<IPagedList<TResult>> GetAllFilteredPagedSelectAsync<TResult>(
                InputModel inputModel,
                Expression<Func<TEntity, TResult>> selector,
                Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
                bool enableTracking = true,
                bool ignoreQueryFilters = false)
        {
            IQueryable<TEntity> query = _dbSet;
            if (!enableTracking) query.AsNoTracking();
            if (include != null) query = include(query);
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();

            if (inputModel != null && inputModel.FilterParam != null && inputModel.FilterParam.Any())
            {
                query = Filter<TEntity>.FilteredData((IQueryable<FilterParams>)inputModel.FilterParam, query) ?? query;
            }

            if (query != null && inputModel != null && inputModel.SortingParams.Any() && Enum.IsDefined(typeof(SortOrders), inputModel.SortingParams.Select(x => x.SortOrder).FirstOrDefault()))
            {
                query = Sorting<TEntity>.SortData(query, (IQueryable<SortingParams>)inputModel.SortingParams);
            }

            return await query.ToPagedListAsync(inputModel.PageSize, inputModel.PageNumber, selector);
        }

        public async Task<TEntity> GetByIdAsync(TIdentification id, bool trackChanges = false)
        {
            var entity = await _dbSet.FindAsync(id);

            if (entity != null && !trackChanges)
            {
                _context.Entry(entity).State = EntityState.Detached;
            }

            return entity;
        }


        public async Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate = null)
        {
            IQueryable<TEntity> query = _dbSet;

            // Soft delete filtresi ekle: IsDeleted = false
            query = query.Where(x => !x.IsDeleted);

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.ToListAsync();
        }


        public IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate = null, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null)
        {
            IQueryable<TEntity> query = _dbSet;
            if (include != null) query = include(query);
            if (predicate != null) query = query.Where(predicate);
            return query;
        }

        public async Task AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Remove(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public TEntity Update(TEntity entity, bool ignoreQueryFilters = false)
        {
            if (ignoreQueryFilters) _context.Set<TEntity>().IgnoreQueryFilters();
            _context.Set<TEntity>().Update(entity);
            _context.Entry(entity).State = EntityState.Modified;
            return entity;
        }

        public List<TEntity> BulkUpdate(List<TEntity> entity)
        {
            _context.UpdateRange(entity);
            return entity;
        }

        public List<TEntity> BulkInsert(List<TEntity> entity)
        {
            _context.AddRange(entity);
            return entity;
        }

        public async Task<List<TEntity>> BulkInsertAsync(List<TEntity> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            return entities;
        }

        public void BulkRemove(List<TEntity> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public Task<int> Count(
           Expression<Func<TEntity, bool>> predicate = null,
           Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
           bool ignoreQueryFilters = false)
        {
            IQueryable<TEntity> query = _dbSet;
            if (predicate != null) query = query.Where(predicate);
            if (include != null) query = include(query);
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();

            return query.CountAsync();
        }

        public async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> include = null,
            bool ignoreQueryFilters = false)
        {
            IQueryable<TEntity> query = _dbSet;
            if (predicate != null) query = query.Where(predicate);
            if (include != null) query = include(query);
            if (ignoreQueryFilters) query = query.IgnoreQueryFilters();

            return await query.AnyAsync();
        }
    }
}
