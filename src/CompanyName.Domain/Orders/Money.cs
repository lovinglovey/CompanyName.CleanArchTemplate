using CompanyName.Domain.Common;

namespace CompanyName.Domain.Orders;

/// <summary>A monetary amount in a specific currency.</summary>
public sealed class Money : ValueObject
{
    /// <summary>The amount.</summary>
    public decimal Amount { get; }

    /// <summary>The ISO 4217 currency code.</summary>
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    /// <summary>Creates an amount.</summary>
    /// <exception cref="ArgumentException">The currency code is invalid.</exception>
    public static Money Create(decimal amount, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);

        if (currency.Length != 3)
        {
            throw new ArgumentException("Currency must be a 3-letter ISO 4217 code.", nameof(currency));
        }

        return new Money(amount, currency.ToUpperInvariant());
    }

    /// <summary>Adds two amounts of the same currency.</summary>
    /// <exception cref="InvalidOperationException">The currencies differ.</exception>
    public Money Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (Currency != other.Currency)
        {
            throw new InvalidOperationException($"Cannot add {Currency} to {other.Currency}.");
        }

        return new Money(Amount + other.Amount, Currency);
    }

    /// <summary>Multiplies the amount by a quantity.</summary>
    public Money Multiply(int quantity) => new(Amount * quantity, Currency);

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Amount} {Currency}";
}
