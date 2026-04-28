using Atm.Domain.ValueObjects;

namespace Atm.Application.Authorization;

public sealed class AdminSessionPrincipal
{
    public AdminSessionPrincipal(SessionKey sessionKey)
    {
        SessionKey = sessionKey;
    }

    public SessionKey SessionKey { get; }
}