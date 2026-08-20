using DDD_WithCleanAndCQRS.Aggregate.ProductAggregate;
using DDD_WithCleanAndCQRS.DTOs;
using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.Validator;
using DDD_WithCleanAndCQRS.Repository;

namespace DDD_WithCleanAndCQRS.Handler.ProductHandler;

public class ProductHandler : IProductHandler
{
    private readonly IProductRepository _repository;
    private readonly RegisterProductDtoValidator _validator;
    private readonly UpdateProductDtoValidator _updateValidator;

    public ProductHandler(IProductRepository repository, RegisterProductDtoValidator validator, UpdateProductDtoValidator updateValidator)
    {
        _repository = repository;
        _validator = validator;
        _updateValidator = updateValidator;
    }

    public async Task<ApiResponse<ProductResponseDto>> CreateProductCommand(RegisterProductDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var validate = _validator.Validate(dto);

            if (!validate.IsValid)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Message = "Validation failed",
                    StatusCode = 400,
                    Data = null,
                    Exception = string.Join("; ", validate.Errors.Select(e => e.ErrorMessage))
                };
            }
            var product = dto.ToEntity();
            var created = await _repository.CreateAsync(product, cancellationToken);

            return new ApiResponse<ProductResponseDto>
            {
                Data = created.ToResponseDto(),
                Message = "Product created successfully",
                StatusCode = 201
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<ProductResponseDto>
            {
                Message = "Failed to create product",
                StatusCode = 500,
                Exception = ex.Message
            };
        }
    }

    public async Task<ApiResponse<ProductResponseDto>> GetProductByIdQuery(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);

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
                Data = product.ToResponseDto(),
                Message = "Product retrieved successfully",
                StatusCode = 200
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<ProductResponseDto>
            {
                Message = "Failed to retrieve product",
                StatusCode = 500,
                Exception = ex.Message
            };
        }
    }

    public async Task<ApiResponse<IEnumerable<ProductResponseDto>>> GetAllProductsQuery(CancellationToken cancellationToken = default)
    {
        try
        {
            var products = await _repository.GetAllAsync(cancellationToken);

            return new ApiResponse<IEnumerable<ProductResponseDto>>
            {
                Data = products.ToResponseDto(),
                Message = "Products retrieved successfully",
                StatusCode = 200
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<IEnumerable<ProductResponseDto>>
            {
                Message = "Failed to retrieve products",
                StatusCode = 500,
                Exception = ex.Message
            };
        }
    }

    public async Task<ApiResponse<ProductResponseDto>> UpdateProductCommand(Guid id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);

            if (product == null)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Message = "Product not found",
                    StatusCode = 404
                };
            }

            var validate = _updateValidator.Validate(dto);

            if (!validate.IsValid)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Message = "Validation failed",
                    StatusCode = 400,
                    Data = null,
                    Exception = string.Join("; ", validate.Errors.Select(e => e.ErrorMessage))
                };
            }

            product.UpdateDetails(dto.Name, dto.Description, dto.Price);
            var updated = await _repository.UpdateAsync(product, cancellationToken);

            return new ApiResponse<ProductResponseDto>
            {
                Data = updated.ToResponseDto(),
                Message = "Product updated successfully",
                StatusCode = 200
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<ProductResponseDto>
            {
                Message = "Failed to update product",
                StatusCode = 500,
                Exception = ex.Message
            };
        }
    }
}
