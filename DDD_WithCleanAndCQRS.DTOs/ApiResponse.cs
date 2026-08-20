namespace DDD_WithCleanAndCQRS.DTOs;

public class ApiResponse<T>
{
    public T? Data { get; set; }
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string? Exception { get; set; }
}
