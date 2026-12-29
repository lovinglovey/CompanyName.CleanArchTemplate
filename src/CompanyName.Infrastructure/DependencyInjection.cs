using CompanyName.Application.Common.Interfaces;
using CompanyName.Domain.Common;
using CompanyName.Infrastructure.Persistence;
using CompanyName.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyName.Infrastructure;

/// <summary>Composition root helpers for the infrastructure layer.</summary>
public static class DependencyInjection
{
    /// <summary>Registers infrastructure services.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="connectionString">The database connection string.</param>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork, AppUnitOfWork>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }

    /// <summary>Registers an in-memory database, for tests and local experimentation.</summary>
    public static IServiceCollection AddInMemoryDatabase(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("AppDb"));
        services.AddScoped<IUnitOfWork, AppUnitOfWork>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }
}
