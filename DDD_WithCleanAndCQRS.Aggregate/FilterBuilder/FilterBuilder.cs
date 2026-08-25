using System.Linq.Expressions;

namespace DDD_WithCleanAndCQRS.Aggregate.FilterBuilder
{
    public class FilterBuilder<T> : IFilterBuilder<T>
    {
        public IQueryable<T> Build(IQueryable<T> source, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
            {
                return source;
            }
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, "Name");
            var constant = Expression.Constant(filter);
            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            var containsExpression = Expression.Call(property, containsMethod!, constant);
            var lambda = Expression.Lambda<Func<T, bool>>(containsExpression, parameter);
            return source.Where(lambda);
        }
    }
}
