namespace Atm.Domain.ValueObjects;

public sealed record AccountNumber
{
    public AccountNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Account number cannot be empty");

        for (int i = 0; i < value.Length; i++)
        {
            if (char.IsDigit(value[i]) is false)
                throw new ArgumentException("Account number must contain only digits");
        }

        if (value.Length < 4 || value.Length > 32)
            throw new ArgumentException("Account number length must be from 4 to 32 digits");

        Value = value;
    }

    public string Value { get; }
}