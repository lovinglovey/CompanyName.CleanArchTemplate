using CompanyName.Application.Orders.CreateOrder;

namespace CompanyName.Api.Endpoints;

/// <summary>HTTP endpoints for orders.</summary>
public static class OrderEndpoints
{
    /// <summary>Maps the order endpoints.</summary>
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        var group = app.MapGroup("/api/orders").WithTags("Orders");

        group.MapPost("/", async (CreateOrderCommand command, CreateOrderHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(command, ct);
            return Results.Created($"/api/orders/{result.OrderId}", result);
        })
        .WithName("CreateOrder")
        .WithSummary("Creates a new order");

        return app;
    }
}
