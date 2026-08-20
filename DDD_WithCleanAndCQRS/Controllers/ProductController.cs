using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.ProductHandler;
using Microsoft.AspNetCore.Mvc;

namespace DDD_WithCleanAndCQRS.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductHandler _handler;

    public ProductController(IProductHandler handler)
    {
        _handler = handler;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProductCommand([FromBody] RegisterProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _handler.CreateProductCommand(dto, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProductByIdQuery(Guid id, CancellationToken cancellationToken)
    {
        var result = await _handler.GetProductByIdQuery(id, cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProductsQuery(CancellationToken cancellationToken)
    {
        var result = await _handler.GetAllProductsQuery(cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProductCommand(Guid id, [FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _handler.UpdateProductCommand(id, dto, cancellationToken);
        return Ok(result);
    }
}
