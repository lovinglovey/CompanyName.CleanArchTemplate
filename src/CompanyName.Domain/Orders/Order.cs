using CompanyName.Domain.Common;

namespace CompanyName.Domain.Orders;

/// <summary>An order aggregate.</summary>
public sealed class Order : AggregateRoot<Guid>
{
    private readonly List<OrderLine> _lines = [];

    private Order()
    {
    }

    /// <summary>The customer identifier.</summary>
    public string CustomerId { get; private set; } = default!;

    /// <summary>The current lifecycle state.</summary>
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;

    /// <summary>The order lines.</summary>
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

    /// <summary>The total order value.</summary>
    public Money Total => _lines.Aggregate(Money.Create(0m, "USD"), (sum, line) => sum.Add(line.Total));

    /// <summary>Creates an order.</summary>
    public static Order Create(string customerId, IEnumerable<OrderLine> lines)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);
        ArgumentNullException.ThrowIfNull(lines);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Status = OrderStatus.Draft,
        };

        order._lines.AddRange(lines);
        order.Raise(new OrderCreated(order.Id, customerId));
        return order;
    }

    /// <summary>Confirms the order.</summary>
    /// <exception cref="InvalidOperationException">The order cannot be confirmed in its current state.</exception>
    public void Confirm()
    {
        if (Status != OrderStatus.Draft)
        {
            throw new InvalidOperationException($"Cannot confirm an order in state {Status}.");
        }

        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("Cannot confirm an order with no lines.");
        }

        Status = OrderStatus.Confirmed;
        Raise(new OrderConfirmed(Id));
    }

    /// <summary>Cancels the order.</summary>
    /// <exception cref="InvalidOperationException">The order cannot be cancelled in its current state.</exception>
    public void Cancel()
    {
        if (Status is OrderStatus.Delivered or OrderStatus.Cancelled)
        {
            throw new InvalidOperationException($"Cannot cancel an order in state {Status}.");
        }

        Status = OrderStatus.Cancelled;
        Raise(new OrderCancelled(Id));
    }

    /// <summary>Marks the order as shipped.</summary>
    /// <exception cref="InvalidOperationException">The order cannot be shipped in its current state.</exception>
    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
        {
            throw new InvalidOperationException($"Cannot ship an order in state {Status}.");
        }

        Status = OrderStatus.Shipped;
        Raise(new OrderShipped(Id));
    }

    /// <summary>Marks the order as delivered.</summary>
    /// <exception cref="InvalidOperationException">The order cannot be delivered in its current state.</exception>
    public void Deliver()
    {
        if (Status != OrderStatus.Shipped)
        {
            throw new InvalidOperationException($"Cannot deliver an order in state {Status}.");
        }

        Status = OrderStatus.Delivered;
        Raise(new OrderDelivered(Id));
    }
}
