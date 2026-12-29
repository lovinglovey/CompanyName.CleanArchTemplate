using CompanyName.Domain.Orders;

namespace CompanyName.Tests.Orders;

public class OrderTests
{
    [Fact]
    public void Create_WithLines_ComputesTotal()
    {
        var lines = new[]
        {
            OrderLine.Create("P1", 2, Money.Create(10.50m, "USD")),
            OrderLine.Create("P2", 1, Money.Create(4.00m, "USD")),
        };

        var order = Order.Create("C1", lines);

        Assert.Equal(25.00m, order.Total.Amount);
        Assert.Equal("USD", order.Total.Currency);
    }

    [Fact]
    public void Confirm_FromDraft_SetsStatusToConfirmed()
    {
        var order = Order.Create("C1", [OrderLine.Create("P1", 1, Money.Create(1m, "USD"))]);

        order.Confirm();

        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void Confirm_WithNoLines_Throws()
    {
        var order = Order.Create("C1", []);

        Assert.Throws<InvalidOperationException>(() => order.Confirm());
    }

    [Fact]
    public void Confirm_WhenAlreadyConfirmed_Throws()
    {
        var order = Order.Create("C1", [OrderLine.Create("P1", 1, Money.Create(1m, "USD"))]);
        order.Confirm();

        Assert.Throws<InvalidOperationException>(() => order.Confirm());
    }

    [Fact]
    public void Cancel_WhenDelivered_Throws()
    {
        var order = Order.Create("C1", [OrderLine.Create("P1", 1, Money.Create(1m, "USD"))]);
        order.Confirm();
        order.Ship();
        order.Deliver();

        Assert.Throws<InvalidOperationException>(() => order.Cancel());
    }

    [Fact]
    public void Ship_FromConfirmed_SetsStatusToShipped()
    {
        var order = Order.Create("C1", [OrderLine.Create("P1", 1, Money.Create(1m, "USD"))]);
        order.Confirm();

        order.Ship();

        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void Deliver_FromShipped_SetsStatusToDelivered()
    {
        var order = Order.Create("C1", [OrderLine.Create("P1", 1, Money.Create(1m, "USD"))]);
        order.Confirm();
        order.Ship();

        order.Deliver();

        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Fact]
    public void Deliver_WhenNotShipped_Throws()
    {
        var order = Order.Create("C1", [OrderLine.Create("P1", 1, Money.Create(1m, "USD"))]);

        Assert.Throws<InvalidOperationException>(() => order.Deliver());
    }

    [Fact]
    public void Money_Add_WithDifferentCurrency_Throws()
    {
        var usd = Money.Create(1m, "USD");
        var cny = Money.Create(1m, "CNY");

        Assert.Throws<InvalidOperationException>(() => usd.Add(cny));
    }

    [Fact]
    public void Money_Equality_IsStructural()
    {
        var a = Money.Create(10m, "USD");
        var b = Money.Create(10m, "usd");

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }
}
