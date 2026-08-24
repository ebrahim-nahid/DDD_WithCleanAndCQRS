namespace DDD_WithCleanAndCQRS.DTOs.Product
{
    public class GetProductDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
