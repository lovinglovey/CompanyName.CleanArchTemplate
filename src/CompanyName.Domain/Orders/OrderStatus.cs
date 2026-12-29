namespace CompanyName.Domain.Orders;

/// <summary>The lifecycle state of an order.</summary>
public enum OrderStatus
{
    /// <summary>The order has been created but not yet confirmed.</summary>
    Draft = 0,

    /// <summary>The order has been confirmed and is being fulfilled.</summary>
    Confirmed = 1,

    /// <summary>The order has been shipped.</summary>
    Shipped = 2,

    /// <summary>The order has been delivered.</summary>
    Delivered = 3,

    /// <summary>The order was cancelled.</summary>
    Cancelled = 4,
}
