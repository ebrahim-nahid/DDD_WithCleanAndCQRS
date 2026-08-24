using DDD_WithCleanAndCQRS.Aggregate.ProductAggregate;
using DDD_WithCleanAndCQRS.DTOs;
using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface;
using DDD_WithCleanAndCQRS.Handler.Implementation.Query;
using DDD_WithCleanAndCQRS.Handler.ProductHandler;
using Microsoft.AspNetCore.Mvc;

namespace DDD_WithCleanAndCQRS.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductHandler _handler;
    private readonly ICommandHandler<RegisterProductDto, ApiResponse<Product>> _createHandler;
    private readonly ICommandHandler<UpdateProductDto, ApiResponse<Product>> _updateHandler;
    private readonly IQueryHandler<GetProductByIdQuery, ApiResponse<ProductResponseDto>> _getByIdHandler;
    private readonly IQueryHandler<GetAllProductsQuery, ApiResponse<IEnumerable<ProductResponseDto>>> _getAllHandler;

    public ProductController(IProductHandler handler, ICommandHandler<RegisterProductDto, ApiResponse<Product>> createHandler, ICommandHandler<UpdateProductDto, ApiResponse<Product>> updateHandler, IQueryHandler<GetProductByIdQuery, ApiResponse<ProductResponseDto>> getByIdHandler, IQueryHandler<GetAllProductsQuery, ApiResponse<IEnumerable<ProductResponseDto>>> getAllHandler)
    {
        _handler = handler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _getByIdHandler = getByIdHandler;
        _getAllHandler = getAllHandler;
    }

    [HttpPost("createProduct")]
    public async Task<IActionResult> CreateProductCommand([FromBody] RegisterProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _createHandler.HandleAsync(dto, cancellationToken);
        return Ok(result);
    }

    [HttpPut("updateProduct")]
    public async Task<IActionResult> UpdateProductCommand([FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _updateHandler.HandleAsync(dto, cancellationToken);
        return Ok(result);
    }

    [HttpGet("productById")]
    public async Task<IActionResult> GetProductByIdQuery(Guid id, CancellationToken cancellationToken)
    {
        var result = await _getByIdHandler.HandleAsync(new GetProductByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProductsQuery(CancellationToken cancellationToken)
    {
        var result = await _getAllHandler.HandleAsync(new GetAllProductsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProductCommand(Guid id, [FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _handler.UpdateProductCommand(id, dto, cancellationToken);
        return Ok(result);
    }
}
