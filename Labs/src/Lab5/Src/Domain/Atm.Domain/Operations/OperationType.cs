namespace Atm.Domain.Operations;

public enum OperationType
{
    Unknown = 0,
    AccountCreated = 1,
    BalanceChecked = 2,
    Deposit = 3,
    Withdraw = 4,
}