namespace Atm.Domain.Common;

public abstract record Result
{
    private Result() { }

    public sealed record Success : Result;

    public sealed record Failure(DomainError Error) : Result;
}