using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Time;
using Atm.Application.Authorization;
using Atm.Application.Contracts.Accounts;
using Atm.Application.Contracts.Accounts.Models;
using Atm.Application.Contracts.Accounts.Operations;
using Atm.Domain.Accounts.Results;
using Atm.Domain.Operations;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Services;

public sealed class AccountService : IAccountService
{
    private readonly IPersistenceContext _context;
    private readonly IClock _clock;
    private readonly SessionAuthorizer _authorizer;

    public AccountService(IPersistenceContext context, IClock clock, SessionAuthorizer authorizer)
    {
        _context = context;
        _clock = clock;
        _authorizer = authorizer;
    }

    public GetBalance.Response GetBalance(GetBalance.Request request)
    {
        SessionAuthorizer.AuthorizeUserResult auth = _authorizer.AuthorizeUser(new SessionKey(request.SessionKey));
        if (auth is SessionAuthorizer.AuthorizeUserResult.Unauthorized u)
            return new GetBalance.Response.Unauthorized(u.Message);

        UserSessionPrincipal principal = ((SessionAuthorizer.AuthorizeUserResult.Success)auth).Principal;
        AccountNumber accountNumber = principal.AccountNumber;

        Domain.Accounts.Account? account = _context.Accounts.Find(accountNumber);
        if (account is null)
            return new GetBalance.Response.Failure("Account not found");

        _context.Operations.Add(new OperationRecord(
            new OperationId(Guid.NewGuid()),
            accountNumber,
            OperationType.BalanceChecked,
            new Money(0m),
            account.Balance,
            _clock.Now));

        return new GetBalance.Response.Success(account.Balance.Value);
    }

    public Deposit.Response Deposit(Deposit.Request request)
    {
        SessionAuthorizer.AuthorizeUserResult auth = _authorizer.AuthorizeUser(new SessionKey(request.SessionKey));
        if (auth is SessionAuthorizer.AuthorizeUserResult.Unauthorized u)
            return new Deposit.Response.Unauthorized(u.Message);

        UserSessionPrincipal principal = ((SessionAuthorizer.AuthorizeUserResult.Success)auth).Principal;
        AccountNumber accountNumber = principal.AccountNumber;

        Domain.Accounts.Account? account = _context.Accounts.Find(accountNumber);
        if (account is null)
            return new Deposit.Response.Failure("Account not found");

        try
        {
            var amount = new Money(request.Amount);
            DepositResult depositResult = account.Deposit(amount);

            if (depositResult is DepositResult.Failure f)
                return new Deposit.Response.Failure(f.Message);

            _context.Accounts.Update(account);

            _context.Operations.Add(new OperationRecord(
                new OperationId(Guid.NewGuid()),
                accountNumber,
                OperationType.Deposit,
                amount,
                account.Balance,
                _clock.Now));

            return new Deposit.Response.Success(new AccountDto(account.Number.Value, account.Balance.Value));
        }
        catch (ArgumentException ex)
        {
            return new Deposit.Response.Failure(ex.Message);
        }
    }

    public Withdraw.Response Withdraw(Withdraw.Request request)
    {
        SessionAuthorizer.AuthorizeUserResult auth = _authorizer.AuthorizeUser(new SessionKey(request.SessionKey));
        if (auth is SessionAuthorizer.AuthorizeUserResult.Unauthorized u)
            return new Withdraw.Response.Unauthorized(u.Message);

        UserSessionPrincipal principal = ((SessionAuthorizer.AuthorizeUserResult.Success)auth).Principal;
        AccountNumber accountNumber = principal.AccountNumber;

        Domain.Accounts.Account? account = _context.Accounts.Find(accountNumber);
        if (account is null)
            return new Withdraw.Response.Failure("Account not found");

        try
        {
            var amount = new Money(request.Amount);
            WithdrawResult withdrawResult = account.Withdraw(amount);

            if (withdrawResult is WithdrawResult.Failure f)
                return new Withdraw.Response.Failure(f.Message);

            _context.Accounts.Update(account);

            _context.Operations.Add(new OperationRecord(
                new OperationId(Guid.NewGuid()),
                accountNumber,
                OperationType.Withdraw,
                amount,
                account.Balance,
                _clock.Now));

            return new Withdraw.Response.Success(new AccountDto(account.Number.Value, account.Balance.Value));
        }
        catch (ArgumentException ex)
        {
            return new Withdraw.Response.Failure(ex.Message);
        }
    }
}
