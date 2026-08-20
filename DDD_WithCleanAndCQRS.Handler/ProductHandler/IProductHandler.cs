using DDD_WithCleanAndCQRS.DTOs;
using DDD_WithCleanAndCQRS.DTOs.Product;

namespace DDD_WithCleanAndCQRS.Handler.ProductHandler;

public interface IProductHandler
{
    Task<ApiResponse<ProductResponseDto>> CreateProductCommand(RegisterProductDto dto, CancellationToken cancellationToken = default);
    Task<ApiResponse<ProductResponseDto>> GetProductByIdQuery(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<ProductResponseDto>>> GetAllProductsQuery(CancellationToken cancellationToken = default);
    Task<ApiResponse<ProductResponseDto>> UpdateProductCommand(Guid id, UpdateProductDto dto, CancellationToken cancellationToken = default);
}
