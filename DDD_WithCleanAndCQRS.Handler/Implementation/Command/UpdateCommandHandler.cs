using DDD_WithCleanAndCQRS.Aggregate.ProductAggregate;
using DDD_WithCleanAndCQRS.DTOs;
using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface;
using DDD_WithCleanAndCQRS.Handler.Validator;
using DDD_WithCleanAndCQRS.Repository;

namespace DDD_WithCleanAndCQRS.Handler.Implementation.Command
{
    public class UpdateCommandHandler : ICommandHandler<UpdateProductDto, ApiResponse<Product>>
    {
        private readonly IProductRepository _productRepository;
        private readonly UpdateProductDtoValidator _validator;

        public UpdateCommandHandler(IProductRepository productRepository, UpdateProductDtoValidator validator)
        {
            _productRepository = productRepository;
            _validator = validator;
        }

        public async Task<ApiResponse<Product>> HandleAsync(UpdateProductDto command, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(command.Id, cancellationToken);
            if (product == null)
            {
                return new ApiResponse<Product>
                {
                    Data = null,
                    Message = "Product not found",
                    StatusCode = 404
                };
            }
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return new ApiResponse<Product>
                {
                    Data = null,
                    Message = "Validation failed: " + string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)),
                    StatusCode = 400
                };
            }
            product.UpdateDetails(command.Name, command.Description, command.Price);
            await _productRepository.UpdateAsync(product, cancellationToken);
            return new ApiResponse<Product>
            {
                Data = product,
                Message = "Product updated successfully",
                StatusCode = 200
            };
        }
    }
}
