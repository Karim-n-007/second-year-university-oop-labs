namespace Atm.Domain.ValueObjects;

public sealed record SessionKey
{
    public SessionKey(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("SessionKey cannot be empty");

        Value = value;
    }

    public Guid Value { get; }

    public SessionKey New() => new(Guid.NewGuid());
}