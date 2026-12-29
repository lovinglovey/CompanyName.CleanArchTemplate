namespace CompanyName.Domain.Orders;

/// <summary>A single line on an order.</summary>
public sealed class OrderLine
{
    private OrderLine()
    {
    }

    /// <summary>The product identifier.</summary>
    public string ProductId { get; private set; } = default!;

    /// <summary>The ordered quantity.</summary>
    public int Quantity { get; private set; }

    /// <summary>The unit price.</summary>
    public Money UnitPrice { get; private set; } = default!;

    /// <summary>The line total.</summary>
    public Money Total => UnitPrice.Multiply(Quantity);

    /// <summary>Creates an order line.</summary>
    public static OrderLine Create(string productId, int quantity, Money unitPrice)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);
        ArgumentNullException.ThrowIfNull(unitPrice);

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "Quantity must be positive.");
        }

        return new OrderLine
        {
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = unitPrice,
        };
    }
}
