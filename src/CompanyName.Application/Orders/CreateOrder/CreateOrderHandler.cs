using CompanyName.Application.Common.Exceptions;
using CompanyName.Application.Common.Interfaces;
using CompanyName.Domain.Common;
using CompanyName.Domain.Orders;

namespace CompanyName.Application.Orders.CreateOrder;

/// <summary>Handles the create-order use case.</summary>
public sealed class CreateOrderHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
{
    /// <summary>Creates the order.</summary>
    /// <exception cref="ValidationException">The command failed validation.</exception>
    public async Task<CreateOrderResult> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        var errors = CreateOrderValidator.Validate(command);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var lines = command.Lines
            .Select(line => OrderLine.Create(
                line.ProductId,
                line.Quantity,
                Money.Create(line.UnitPrice, line.Currency)))
            .ToList();

        var order = Order.Create(command.CustomerId, lines);

        await orderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var total = order.Total;
        return new CreateOrderResult(order.Id, total.Amount, total.Currency);
    }
}
