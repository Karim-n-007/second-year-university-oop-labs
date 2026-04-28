using Atm.Application.Abstractions.Security;

namespace Atm.Infrastructure.Persistence.Security;

public sealed class SystemPasswordProvider : ISystemPasswordProvider
{
    private readonly string _expectedPassword;

    public SystemPasswordProvider(string expectedPassword)
    {
        _expectedPassword = string.IsNullOrWhiteSpace(expectedPassword) ? "admin" : expectedPassword;
    }

    public bool IsValid(string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(providedPassword))
            return false;

        return string.Equals(providedPassword, _expectedPassword, StringComparison.Ordinal);
    }
}