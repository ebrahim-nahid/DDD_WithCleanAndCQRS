namespace DDD_WithCleanAndCQRS.Aggregate.FilterBuilder
{
    public interface IFilterBuilder<T>
    {
        IQueryable<T> Build(IQueryable<T> source, string filter);
    }
}
