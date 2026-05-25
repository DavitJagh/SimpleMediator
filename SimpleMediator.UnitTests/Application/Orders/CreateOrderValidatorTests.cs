using FluentAssertions;
using SimpleMediator.Application.Orders.Commands;

namespace SimpleMediator.UnitTests.Application.Orders;

public class CreateOrderValidatorTests
{
    private readonly CreateOrderValidator _validator = new();

    [Fact]
    public void Validate_ShouldHaveError_WhenProductIdIsEmpty()
    {
        var command = new CreateOrderCommand("", 5);
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ProductId");
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenQuantityIsZeroOrLess()
    {
        var command = new CreateOrderCommand("P-1", 0);
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Quantity");
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenCommandIsValid()
    {
        var command = new CreateOrderCommand("P-1", 1);
        var result = _validator.Validate(command);
        result.IsValid.Should().BeTrue();
    }
}
