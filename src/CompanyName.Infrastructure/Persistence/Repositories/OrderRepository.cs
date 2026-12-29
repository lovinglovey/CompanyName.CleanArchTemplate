using CompanyName.Application.Common.Interfaces;
using CompanyName.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace CompanyName.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IOrderRepository"/>.</summary>
public sealed class OrderRepository(AppDbContext dbContext) : IOrderRepository
{
    /// <inheritdoc />
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(Order aggregate, CancellationToken cancellationToken = default) =>
        await dbContext.Orders.AddAsync(aggregate, cancellationToken);

    /// <inheritdoc />
    public void Remove(Order aggregate) => dbContext.Orders.Remove(aggregate);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Order>> ListByCustomerAsync(string customerId, CancellationToken cancellationToken = default) =>
        await dbContext.Orders
            .Where(o => o.CustomerId == customerId)
            .ToListAsync(cancellationToken);
}
