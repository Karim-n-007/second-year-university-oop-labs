using Atm.Domain.ValueObjects;

namespace Atm.Application.Authorization;

public sealed class UserSessionPrincipal
{
    public UserSessionPrincipal(SessionKey sessionKey, AccountNumber accountNumber)
    {
        SessionKey = sessionKey;
        AccountNumber = accountNumber;
    }

    public SessionKey SessionKey { get; }

    public AccountNumber AccountNumber { get; }
}