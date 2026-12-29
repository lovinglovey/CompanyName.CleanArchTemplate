namespace CompanyName.Application.Orders.CreateOrder;

/// <summary>
/// Validates a <see cref="CreateOrderCommand"/>. Kept dependency-free so the application layer
/// does not take a dependency on a validation framework.
/// </summary>
public static class CreateOrderValidator
{
    /// <summary>Validates the command.</summary>
    /// <returns>A dictionary of failures; empty when the command is valid.</returns>
    public static IReadOnlyDictionary<string, string[]> Validate(CreateOrderCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(command.CustomerId))
        {
            errors[nameof(command.CustomerId)] = ["CustomerId is required."];
        }

        if (command.Lines is null || command.Lines.Count == 0)
        {
            errors[nameof(command.Lines)] = ["At least one order line is required."];
            return errors;
        }

        for (var i = 0; i < command.Lines.Count; i++)
        {
            var line = command.Lines[i];

            if (string.IsNullOrWhiteSpace(line.ProductId))
            {
                errors[$"{nameof(command.Lines)}[{i}].{nameof(line.ProductId)}"] = ["ProductId is required."];
            }

            if (line.Quantity <= 0)
            {
                errors[$"{nameof(command.Lines)}[{i}].{nameof(line.Quantity)}"] = ["Quantity must be positive."];
            }

            if (line.UnitPrice < 0)
            {
                errors[$"{nameof(command.Lines)}[{i}].{nameof(line.UnitPrice)}"] = ["UnitPrice cannot be negative."];
            }

            if (string.IsNullOrWhiteSpace(line.Currency) || line.Currency.Length != 3)
            {
                errors[$"{nameof(command.Lines)}[{i}].{nameof(line.Currency)}"] = ["Currency must be a 3-letter ISO 4217 code."];
            }
        }

        return errors;
    }
}
