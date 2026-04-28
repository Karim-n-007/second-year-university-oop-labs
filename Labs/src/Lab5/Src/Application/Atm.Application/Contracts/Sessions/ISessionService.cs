using Atm.Application.Contracts.Sessions.Operations;

namespace Atm.Application.Contracts.Sessions;

public interface ISessionService
{
    CreateUserSessionResponse CreateUser(CreateUserSessionRequest request);
}