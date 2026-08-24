using DDD_WithCleanAndCQRS.DTOs;
using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface;
using DDD_WithCleanAndCQRS.Repository;

namespace DDD_WithCleanAndCQRS.Handler.Implementation.Query
{
    public sealed record GetProductByIdQuery(Guid Id);

    public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, ApiResponse<ProductResponseDto>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ApiResponse<ProductResponseDto>> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(query.Id, cancellationToken);
            if (product == null)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Message = "Product not found",
                    StatusCode = 404
                };
            }
            return new ApiResponse<ProductResponseDto>
            {
                Data = new ProductResponseDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt
                },
                Message = "Product retrieved successfully",
                StatusCode = 200
            };
        }
    }
}
