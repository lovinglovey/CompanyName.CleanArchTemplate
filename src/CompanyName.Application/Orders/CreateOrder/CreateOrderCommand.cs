namespace CompanyName.Application.Orders.CreateOrder;

/// <summary>Command to create a new order.</summary>
/// <param name="CustomerId">The customer placing the order.</param>
/// <param name="Lines">The lines to order.</param>
public sealed record CreateOrderCommand(
    string CustomerId,
    IReadOnlyList<CreateOrderLine> Lines);

/// <summary>A single line in a create-order command.</summary>
/// <param name="ProductId">The product identifier.</param>
/// <param name="Quantity">The ordered quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
public sealed record CreateOrderLine(
    string ProductId,
    int Quantity,
    decimal UnitPrice,
    string Currency);
