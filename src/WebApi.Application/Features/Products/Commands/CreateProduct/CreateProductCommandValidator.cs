using FluentValidation;

namespace WebApi.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000);

        RuleFor(x => x.PriceAmount)
            .GreaterThanOrEqualTo(0m);

        RuleFor(x => x.PriceCurrency)
            .NotEmpty()
            .Length(3);
    }
}
