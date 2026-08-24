namespace DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface
{
    public interface ICommandHandler<TCommand, TResponse> where TCommand : class where TResponse : class
    {
        Task<TResponse> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
    }
}
