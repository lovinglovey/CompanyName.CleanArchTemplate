using CompanyName.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace CompanyName.Infrastructure.Persistence;

/// <summary>EF Core implementation of <see cref="IUnitOfWork"/>.</summary>
public sealed class AppUnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    /// <inheritdoc />
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
