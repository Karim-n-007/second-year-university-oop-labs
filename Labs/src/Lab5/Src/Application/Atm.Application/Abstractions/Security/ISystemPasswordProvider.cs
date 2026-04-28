namespace Atm.Application.Abstractions.Security;

public interface ISystemPasswordProvider
{
    bool IsValid(string providedPassword);
}