using DDD_WithCleanAndCQRS.DTOs.Product;
using DDD_WithCleanAndCQRS.Handler.Validator;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<DDD_WithCleanAndCQRS.Repository.AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<DDD_WithCleanAndCQRS.Repository.IProductRepository, DDD_WithCleanAndCQRS.Repository.ProductRepository>();
builder.Services.AddScoped<DDD_WithCleanAndCQRS.Handler.ProductHandler.IProductHandler, DDD_WithCleanAndCQRS.Handler.ProductHandler.ProductHandler>();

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
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
