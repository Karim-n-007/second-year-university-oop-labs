namespace Atm.Domain.ValueObjects;

public sealed record OperationId
{
    public OperationId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("OperationId cannot be empty");

        Value = value;
    }

    public Guid Value { get; }

    public OperationId New() => new(Guid.NewGuid());
}