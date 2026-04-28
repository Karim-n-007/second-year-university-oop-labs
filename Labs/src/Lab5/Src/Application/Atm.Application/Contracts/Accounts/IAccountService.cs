using Atm.Application.Contracts.Accounts.Operations;

namespace Atm.Application.Contracts.Accounts;

public interface IAccountService
{
    GetBalance.Response GetBalance(GetBalance.Request request);

    Deposit.Response Deposit(Deposit.Request request);

    Withdraw.Response Withdraw(Withdraw.Request request);
}