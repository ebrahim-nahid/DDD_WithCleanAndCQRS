namespace DDD_WithCleanAndCQRS.DTOs.Product
{
    public class GetFilteredProductResponse
    {
        public IEnumerable<GetProductDto> Products { get; set; } = new List<GetProductDto>();
    }
}
