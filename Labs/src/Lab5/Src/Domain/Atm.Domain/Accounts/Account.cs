using Atm.Domain.Accounts.Results;
using Atm.Domain.ValueObjects;

namespace Atm.Domain.Accounts;

public sealed class Account
{
    public Account(AccountNumber number, PinCode pinCode, Money balance)
    {
        Number = number;
        PinCode = pinCode;
        Balance = balance;
    }

    public AccountNumber Number { get; }

    public Money Balance { get; private set; }

    private PinCode PinCode { get; }

    public bool VerifyPin(PinCode pinCode) => PinCode.Value == pinCode.Value;

    public DepositResult Deposit(Money amount)
    {
        if (amount.Value <= 0)
            return new DepositResult.Failure("Deposit amount must be positive");

        Balance = Balance.Add(amount);
        return new DepositResult.Success(Balance);
    }

    public WithdrawResult Withdraw(Money amount)
    {
        if (amount.Value <= 0)
            return new WithdrawResult.Failure("Withdraw amount must be positive");

        if (Balance.IsLessThan(amount))
            return new WithdrawResult.Failure("Not enough money");

        Balance = Balance.Subtract(amount);
        return new WithdrawResult.Success(Balance);
    }
}