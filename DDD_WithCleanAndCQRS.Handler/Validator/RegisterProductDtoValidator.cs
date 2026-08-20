using FluentValidation;
using DDD_WithCleanAndCQRS.DTOs.Product;

namespace DDD_WithCleanAndCQRS.DTOs.Product;

public class RegisterProductDtoValidator : AbstractValidator<RegisterProductDto>
{
    public RegisterProductDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero");
    }
}
