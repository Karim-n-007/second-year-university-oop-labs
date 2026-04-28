using Atm.Domain.ValueObjects;

namespace Atm.Domain.Operations;

public sealed record OperationRecord(
    OperationId Id,
    AccountNumber AccountNumber,
    OperationType Type,
    Money Amount,
    Money BalanceAfter,
    DateTimeOffset OccurredAt);