namespace Atm.Domain.Common;

public sealed record DomainError(ErrorCode Code, string Message)
{
    public DomainError InvalidArgument(string message) =>
        new(ErrorCode.InvalidArgument, message);

    public DomainError InvalidCredentials(string message) =>
        new(ErrorCode.InvalidCredentials, message);

    public DomainError Unauthorized(string message) =>
        new(ErrorCode.Unauthorized, message);

    public DomainError NotFound(ErrorCode code, string message) =>
        new(code, message);

    public DomainError Business(ErrorCode code, string message) =>
        new(code, message);
}