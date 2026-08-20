using DDD_WithCleanAndCQRS.DTOs.Product;

namespace DDD_WithCleanAndCQRS.Aggregate.ProductAggregate;

public static class ProductMapper
{
    public static Product ToEntity(this RegisterProductDto dto)
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price
        };
    }

    public static ProductResponseDto ToResponseDto(this Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    public static IEnumerable<ProductResponseDto> ToResponseDto(this IEnumerable<Product> products)
    {
        return products.Select(p => p.ToResponseDto());
    }
}
