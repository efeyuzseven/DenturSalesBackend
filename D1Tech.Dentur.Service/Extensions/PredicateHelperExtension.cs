using D1Tech.Dentur.Service.Utilities;
using D1Tech.Core.Entities.Abstracts;
using System.Linq.Expressions;

namespace D1Tech.Dentur.Service.Extensions
{
    public static class PredicateHelperExtension
    {
        public static Expression<Func<TEntity, bool>> BuildPredicate<TEntity, TSearchDto>(this TSearchDto searchDto)
            where TEntity : IEntity, new()
            where TSearchDto : IDTO, new()
        {
            return PredicateHelper<TEntity, TSearchDto>.Predicate(searchDto);
        }

        public static Expression<Func<TEntity, bool>> AddExpression<TEntity>(this Expression<Func<TEntity, bool>> left, Expression<Func<TEntity, bool>> right)
            where TEntity : IEntity, new()
        {
            var param = Expression.Parameter(typeof(TEntity), "x");
            var body = Expression.AndAlso(
                       Expression.Invoke(left, param),
                       Expression.Invoke(right, param));

            return Expression.Lambda<Func<TEntity, bool>>(body, param);
        }
    }
}
