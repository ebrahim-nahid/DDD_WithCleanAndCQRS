using DDD_WithCleanAndCQRS.Aggregate.ProductAggregate;
using DDD_WithCleanAndCQRS.DTOs;
using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface;
using DDD_WithCleanAndCQRS.Repository;

namespace DDD_WithCleanAndCQRS.Handler.Implementation.Command
{
    public class CreateProductHandler : ICommandHandler<RegisterProductDto, ApiResponse<Product>>
    {
        private readonly IProductRepository _productRepository;
        private readonly RegisterProductDtoValidator _validator;
        public CreateProductHandler(IProductRepository productRepository, RegisterProductDtoValidator validator)
        {
            _productRepository = productRepository;
            _validator = validator;
        }
        public async Task<ApiResponse<Product>> HandleAsync(RegisterProductDto command, CancellationToken cancellationToken = default)
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return new ApiResponse<Product>
                {
                    Data = null,
                    Message = "Validation failed",
                    StatusCode = 400,
                    Exception = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }
            var product = command.ToEntity();
            var created = await _productRepository.CreateAsync(product, cancellationToken);
            return new ApiResponse<Product>
            {
                Data = product,
                Message = "Product created successfully",
                StatusCode = 201,
                Exception = null
            };
        }
    }
}
