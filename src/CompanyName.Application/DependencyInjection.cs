using Microsoft.Extensions.DependencyInjection;

namespace CompanyName.Application;

/// <summary>Composition root helpers for the application layer.</summary>
public static class DependencyInjection
{
    /// <summary>Registers application-layer services.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<Orders.CreateOrder.CreateOrderHandler>();

        return services;
    }
}
