namespace Atm.Application.Contracts.Sessions.Operations;

public sealed record CreateUserSessionRequest(string AccountNumber, string PinCode);