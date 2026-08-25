using DDD_WithCleanAndCQRS.Aggregate.FilterBuilder;
using DDD_WithCleanAndCQRS.Aggregate.ProductAggregate;
using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface;
using DDD_WithCleanAndCQRS.Repository;

namespace DDD_WithCleanAndCQRS.Handler.Implementation.Query
{
    public sealed record GetFilteredProductQuery(string Name, decimal? MinPrice, decimal? MaxPrice);
    public class GetFilteredProduct : IQueryHandler<GetFilteredProductQuery, GetFilteredProductResponse>
    {
        private readonly IProductRepository _productRepository;
        private readonly IFilterBuilder<Product> _filterBuilder;
        public GetFilteredProduct(IProductRepository productRepository, IFilterBuilder<Product> filterBuilder)
        {
            _productRepository = productRepository;
            _filterBuilder = filterBuilder;
        }
        public async Task<GetFilteredProductResponse> HandleAsync(GetFilteredProductQuery query, CancellationToken cancellationToken = default)
        {
            var products = await _productRepository.GetAllAsync();
            var filter = _filterBuilder.Build(products, query.Name);
            return new GetFilteredProductResponse
            {
                Products = filter
            };
        }
    }
}
