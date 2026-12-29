using CompanyName.Application.Orders.CreateOrder;

namespace CompanyName.Tests.Orders;

public class CreateOrderValidatorTests
{
    [Fact]
    public void Validate_WithValidCommand_ReturnsNoErrors()
    {
        var command = new CreateOrderCommand(
            "C1",
            [new CreateOrderLine("P1", 2, 10.50m, "USD")]);

        var errors = CreateOrderValidator.Validate(command);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_WithBlankCustomerId_ReturnsError()
    {
        var command = new CreateOrderCommand(
            "  ",
            [new CreateOrderLine("P1", 2, 10.50m, "USD")]);

        var errors = CreateOrderValidator.Validate(command);

        Assert.True(errors.ContainsKey(nameof(command.CustomerId)));
    }

    [Fact]
    public void Validate_WithNoLines_ReturnsError()
    {
        var command = new CreateOrderCommand("C1", []);

        var errors = CreateOrderValidator.Validate(command);

        Assert.True(errors.ContainsKey(nameof(command.Lines)));
    }

    [Fact]
    public void Validate_WithNegativeQuantity_ReturnsError()
    {
        var command = new CreateOrderCommand(
            "C1",
            [new CreateOrderLine("P1", 0, 10.50m, "USD")]);

        var errors = CreateOrderValidator.Validate(command);

        Assert.True(errors.ContainsKey($"{nameof(command.Lines)}[0].Quantity"));
    }
}
