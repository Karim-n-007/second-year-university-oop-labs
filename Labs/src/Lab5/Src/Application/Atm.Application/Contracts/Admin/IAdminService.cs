using Atm.Application.Contracts.Accounts.Operations;
using Atm.Application.Contracts.Sessions.Operations;

namespace Atm.Application.Contracts.Admin;

public interface IAdminService
{
    CreateAdminSession.Response CreateAdminSession(CreateAdminSession.Request request);

    CreateAccount.Response CreateAccount(CreateAccount.Request request);
}