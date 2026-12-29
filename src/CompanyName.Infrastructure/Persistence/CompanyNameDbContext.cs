using CompanyName.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace CompanyName.Infrastructure.Persistence;

/// <summary>The EF Core database context for the solution.</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Order aggregates.</summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>Configures the model.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.CustomerId).HasMaxLength(128).IsRequired();
            builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(32);
            builder.OwnsMany(o => o.Lines, lines =>
            {
                lines.ToTable("OrderLines");
                lines.WithOwner().HasForeignKey("OrderId");
                lines.Property(l => l.ProductId).HasMaxLength(128).IsRequired();
                lines.Property(l => l.UnitPrice).HasConversion(
                    v => v.Amount,
                    v => Domain.Orders.Money.Create(v, "USD"));
                lines.Ignore(l => l.Total);
            });
            builder.Ignore(o => o.Total);
            builder.Ignore(o => o.Lines);
            builder.Metadata.FindNavigation(nameof(Order.Lines))!.SetPropertyAccessMode(PropertyAccessMode.Property);
        });
    }
}
