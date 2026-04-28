namespace Atm.Application.Contracts.Operations.Models;

public sealed record OperationDto(
    Guid Id,
    string Type,
    decimal Amount,
    decimal BalanceAfter,
    DateTimeOffset OccurredAt);