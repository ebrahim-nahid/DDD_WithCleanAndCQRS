using DDD_WithCleanAndCQRS.Aggregate.ProductAggregate;

namespace DDD_WithCleanAndCQRS.Repository;

public interface IProductRepository
{
    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task<IQueryable<Product>> GetAllAsync();
}
