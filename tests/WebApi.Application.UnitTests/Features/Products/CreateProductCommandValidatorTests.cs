using WebApi.Application.Features.Products.Commands.CreateProduct;

namespace WebApi.Application.UnitTests.Features.Products;

public sealed class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_Should_Pass()
    {
        var cmd = new CreateProductCommand("Widget", "desc", 9.99m, "USD");

        var result = _validator.Validate(cmd);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "USD")]
    [InlineData("Widget", "US")]
    [InlineData("Widget", "")]
    public void InvalidCommand_Should_Fail(string name, string currency)
    {
        var cmd = new CreateProductCommand(name, "desc", 1m, currency);

        var result = _validator.Validate(cmd);

        result.IsValid.Should().BeFalse();
    }
}
