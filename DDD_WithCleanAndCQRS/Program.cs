using DDD_WithCleanAndCQRS.Aggregate.ProductAggregate;
using DDD_WithCleanAndCQRS.DTOs;
using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.GenericHandlerInterface;
using DDD_WithCleanAndCQRS.Handler.Implementation.Command;
using DDD_WithCleanAndCQRS.Handler.Implementation.Query;
using DDD_WithCleanAndCQRS.Handler.ProductHandler;
using DDD_WithCleanAndCQRS.Handler.Validator;
using DDD_WithCleanAndCQRS.Repository;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductHandler, ProductHandler>();
builder.Services.AddScoped<ICommandHandler<RegisterProductDto, ApiResponse<Product>>, CreateProductHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateProductDto, ApiResponse<Product>>, UpdateCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetProductByIdQuery, ApiResponse<ProductResponseDto>>, GetProductByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetAllProductsQuery, ApiResponse<IEnumerable<ProductResponseDto>>>, GetAllProductsQueryHandler>();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddScoped<RegisterProductDtoValidator>();
builder.Services.AddScoped<UpdateProductDtoValidator>();

builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
