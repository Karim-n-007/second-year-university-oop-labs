namespace Atm.Domain.ValueObjects;

public sealed record PinCode
{
    public PinCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Pin code cannot be empty");

        if (value.Length != 4)
            throw new ArgumentException("Pin code must be exactly 4 digits");

        for (int i = 0; i < value.Length; i++)
        {
            if (char.IsDigit(value[i]) is false)
                throw new ArgumentException("Pin code must contain only digits");
        }

        Value = value;
    }

    public string Value { get; }
}