using D1Tech.Core.Entities.Abstracts;
using System.Linq.Expressions;
using System.Reflection;

namespace D1Tech.Dentur.Service.Utilities
{
    public class PredicateHelper<TEntity, TSearchDto>
        where TEntity : IEntity, new()
        where TSearchDto : IDTO, new()
    {
        public static Expression<Func<TEntity, bool>> Predicate(TSearchDto searchDto)

        {
            var entityType = typeof(TEntity);
            var parameterExpression = Expression.Parameter(entityType, "x");
            Expression finalExpression = Expression.Constant(true);

            foreach (var property in searchDto.GetType().GetProperties())
            {
                var entityProperty = GetProperty(entityType, property);
                if (entityProperty != null && property.GetValue(searchDto) != null)
                {
                    if (property.PropertyType == typeof(string))
                    {
                        finalExpression = Contains(searchDto, parameterExpression, finalExpression, property, entityProperty);
                    }
                    else if (property.PropertyType == typeof(DateTime?))
                    {
                        if (property.Name.StartsWith("Start"))
                        {
                            finalExpression = GraterThanOrEqual(searchDto, parameterExpression, finalExpression, property, entityProperty);
                        }
                        else if (property.Name.StartsWith("End"))
                        {
                            finalExpression = LessThanOrEqual(searchDto, parameterExpression, finalExpression, property, entityProperty);
                        }
                        else
                        {
                            finalExpression = Equal(searchDto, parameterExpression, finalExpression, property, entityProperty);
                        }
                    }
                    else if (property.PropertyType == typeof(Int32?))
                    {
                        finalExpression = Equal(searchDto, parameterExpression, finalExpression, property, entityProperty);
                    }
                    else if (property.PropertyType.IsEnum)
                    {
                        finalExpression = Equal(searchDto, parameterExpression, finalExpression, property, entityProperty);
                    }
                    else if (Nullable.GetUnderlyingType(property.PropertyType)?.IsEnum == true)
                    {
                        finalExpression = Equal(searchDto, parameterExpression, finalExpression, property, entityProperty);
                    }
                }
            }
            return Expression.Lambda<Func<TEntity, bool>>(finalExpression, parameterExpression);
        }

        private static PropertyInfo GetProperty(Type entityType, PropertyInfo property)
        {
            if (property.Name.StartsWith("Start") && property.Name.Contains("Date"))
            {
                return entityType.GetProperty(property.Name.Replace("Start", ""));
            }
            else if (property.Name.StartsWith("End") && property.Name.Contains("Date"))
            {
                return entityType.GetProperty(property.Name.Replace("End", ""));
            }

            return entityType.GetProperty(property.Name);
        }

        private static Expression GraterThanOrEqual(TSearchDto searchDto, ParameterExpression parameterExpression, Expression finalExpression, PropertyInfo property, PropertyInfo entityProperty)
        {
            var searchDate = (DateTime)property.GetValue(searchDto);
            var entityDateValue = Expression.Property(parameterExpression, entityProperty);
            var greaterThanOrEqualExpression = Expression.GreaterThanOrEqual(entityDateValue, Expression.Constant(searchDate.Date));
            //var lessThanExpression = Expression.LessThan(entityDateValue, Expression.Constant(searchDate.Date.AddDays(1)));
            //var dateComparisonExpression = Expression.AndAlso(greaterThanOrEqualExpression, lessThanExpression);
            finalExpression = Expression.AndAlso(finalExpression, greaterThanOrEqualExpression);
            return finalExpression;
        }

        private static Expression LessThanOrEqual(TSearchDto searchDto, ParameterExpression parameterExpression, Expression finalExpression, PropertyInfo property, PropertyInfo entityProperty)
        {
            var searchDate = (DateTime)property.GetValue(searchDto);
            var entityDateValue = Expression.Property(parameterExpression, entityProperty);
            var lessThanOrEqualExpression = Expression.LessThanOrEqual(entityDateValue, Expression.Constant(searchDate.Date));
            //var lessThanExpression = Expression.LessThan(entityDateValue, Expression.Constant(searchDate.Date.AddDays(1)));
            //var dateComparisonExpression = Expression.AndAlso(greaterThanOrEqualExpression, lessThanExpression);



            finalExpression = Expression.AndAlso(finalExpression, lessThanOrEqualExpression);
            return finalExpression;
        }

        private static Expression Equal(TSearchDto searchDto, ParameterExpression parameterExpression, Expression finalExpression, PropertyInfo property, PropertyInfo entityProperty)
        {
            var searchValue = property.GetValue(searchDto);
            var entityValue = Expression.Property(parameterExpression, entityProperty);
            //var EqualExpression = Expression.Equal(entityValue, Expression.Constant(searchValue));
            //var lessThanExpression = Expression.LessThan(entityDateValue, Expression.Constant(searchDate.Date.AddDays(1)));
            //var dateComparisonExpression = Expression.AndAlso(greaterThanOrEqualExpression, lessThanExpression);

            Expression equalExpression;
            if (searchValue.GetType() == typeof(int))
            {
                var nullableEntityValue = Expression.Convert(entityValue, typeof(int));
                equalExpression = Expression.Equal(nullableEntityValue, Expression.Constant(searchValue));
            }
            else
            {
                equalExpression = Expression.Equal(entityValue, Expression.Constant(searchValue));
            }

            finalExpression = Expression.AndAlso(finalExpression, equalExpression);
            return finalExpression;
        }

        private static Expression Contains(TSearchDto searchDto, ParameterExpression parameterExpression, Expression finalExpression, PropertyInfo property, PropertyInfo entityProperty)
        {
            var searchValue = property.GetValue(searchDto) as string ?? "";
            var entityPropertyValue = Expression.Property(parameterExpression, entityProperty);
            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            var searchValueExpression = Expression.Constant(searchValue);
            var containsExpression = Expression.Call(entityPropertyValue, containsMethod, searchValueExpression);

            finalExpression = Expression.AndAlso(finalExpression, containsExpression);
            return finalExpression;
        }

    }
}
