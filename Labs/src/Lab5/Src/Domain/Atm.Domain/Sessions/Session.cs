using Atm.Domain.ValueObjects;

namespace Atm.Domain.Sessions;

public sealed class Session
{
    public Session(SessionKey key, SessionType type, AccountNumber? accountNumber)
    {
        if (type == SessionType.User && accountNumber is null)
            throw new ArgumentException("User session must have account number");

        if (type == SessionType.Admin && accountNumber is not null)
            throw new ArgumentException("Admin session cannot have account number");

        Key = key;
        Type = type;
        AccountNumber = accountNumber;
    }

    public SessionKey Key { get; }

    public SessionType Type { get; }

    public AccountNumber? AccountNumber { get; }
}