namespace DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface
{
    public interface IQueryHandler<TQuery, TResponse> where TQuery : class where TResponse : class
    {
        Task<TResponse> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
    }
}
