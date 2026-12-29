using CompanyName.Domain.Orders;

namespace CompanyName.Application.Common.Interfaces;

/// <summary>Order persistence abstraction, expressed in domain terms.</summary>
public interface IOrderRepository : Domain.Common.IRepository<Order, Guid>
{
    /// <summary>Lists orders for a customer.</summary>
    Task<IReadOnlyList<Order>> ListByCustomerAsync(string customerId, CancellationToken cancellationToken = default);
}
