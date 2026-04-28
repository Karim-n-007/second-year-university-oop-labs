namespace Atm.Domain.ValueObjects;

public sealed record Money
{
    public Money(decimal value)
    {
        if (value < 0)
            throw new ArgumentException("Money cannot be negative");

        Value = value;
    }

    public decimal Value { get; }

    public Money Add(Money other) => new(Value + other.Value);

    public Money Subtract(Money other)
    {
        decimal result = Value - other.Value;
        if (result < 0)
            throw new InvalidOperationException("Money cannot become negative");

        return new Money(result);
    }

    public bool IsLessThan(Money other) => Value < other.Value;
}