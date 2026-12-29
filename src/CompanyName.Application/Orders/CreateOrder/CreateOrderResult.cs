namespace CompanyName.Application.Orders.CreateOrder;

/// <summary>The outcome of creating an order.</summary>
/// <param name="OrderId">The new order identifier.</param>
/// <param name="Total">The order total.</param>
/// <param name="Currency">The currency of the total.</param>
public sealed record CreateOrderResult(Guid OrderId, decimal Total, string Currency);
