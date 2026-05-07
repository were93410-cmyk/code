using WebApi.Domain.Entities;
using WebApi.Domain.Enums;
using WebApi.Domain.Exceptions;
using WebApi.Domain.ValueObjects;

namespace WebApi.Domain.UnitTests.Entities;

public sealed class ProductTests
{
    private static readonly DateTimeOffset Now = new(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_Should_InitialiseProductInDraftStatus()
    {
        var product = Product.Create("Widget", "A useful widget", new Money(9.99m, "USD"), Now);

        product.Name.Should().Be("Widget");
        product.Status.Should().Be(ProductStatus.Draft);
        product.CreatedAtUtc.Should().Be(Now);
        product.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void Create_Should_ThrowDomainException_WhenNameIsBlank()
    {
        var act = () => Product.Create(" ", "desc", new Money(1m, "USD"), Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Activate_Should_TransitionFromDraftToActive()
    {
        var product = Product.Create("Widget", string.Empty, new Money(1m, "USD"), Now);

        product.Activate(Now);

        product.Status.Should().Be(ProductStatus.Active);
        product.UpdatedAtUtc.Should().Be(Now);
    }

    [Fact]
    public void Activate_Should_ThrowDomainException_WhenArchived()
    {
        var product = Product.Create("Widget", string.Empty, new Money(1m, "USD"), Now);
        product.Archive(Now);

        var act = () => product.Activate(Now);

        act.Should().Throw<DomainException>();
    }
}
