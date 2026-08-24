using DDD_WithCleanAndCQRS.DTOs;
using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface;
using DDD_WithCleanAndCQRS.Repository;

namespace DDD_WithCleanAndCQRS.Handler.Implementation.Query
{
    public sealed record GetAllProductsQuery;

    public class GetAllProductsQueryHandler : IQueryHandler<GetAllProductsQuery, ApiResponse<IEnumerable<ProductResponseDto>>>
    {
        private readonly IProductRepository _productRepository;

        public GetAllProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ApiResponse<IEnumerable<ProductResponseDto>>> HandleAsync(GetAllProductsQuery query, CancellationToken cancellationToken = default)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);

            return new ApiResponse<IEnumerable<ProductResponseDto>>
            {
                Data = products.Select(product => new ProductResponseDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt
                }),
                Message = "Products retrieved successfully",
                StatusCode = 200
            };
        }
    }
}
