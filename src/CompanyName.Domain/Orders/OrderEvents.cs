using CompanyName.Domain.Common;

namespace CompanyName.Domain.Orders;

/// <summary>Raised when an order is created.</summary>
public sealed record OrderCreated(Guid OrderId, string CustomerId) : DomainEvent;

/// <summary>Raised when an order is confirmed.</summary>
public sealed record OrderConfirmed(Guid OrderId) : DomainEvent;

/// <summary>Raised when an order is cancelled.</summary>
public sealed record OrderCancelled(Guid OrderId) : DomainEvent;

/// <summary>Raised when an order is shipped.</summary>
public sealed record OrderShipped(Guid OrderId) : DomainEvent;

/// <summary>Raised when an order is delivered.</summary>
public sealed record OrderDelivered(Guid OrderId) : DomainEvent;
