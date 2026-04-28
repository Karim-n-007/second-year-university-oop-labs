using Atm.Application.Contracts.Sessions.Models;

namespace Atm.Application.Contracts.Sessions.Operations;

public abstract record CreateUserSessionResponse
{
    private CreateUserSessionResponse() { }

    public sealed record Success(SessionDto Session) : CreateUserSessionResponse;

    public sealed record Unauthorized(string Message) : CreateUserSessionResponse;

    public sealed record Failure(string Message) : CreateUserSessionResponse;
}