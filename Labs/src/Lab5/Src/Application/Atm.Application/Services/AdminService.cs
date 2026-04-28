using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Security;
using Atm.Application.Abstractions.Time;
using Atm.Application.Authorization;
using Atm.Application.Contracts.Accounts.Models;
using Atm.Application.Contracts.Accounts.Operations;
using Atm.Application.Contracts.Admin;
using Atm.Application.Contracts.Sessions.Models;
using Atm.Application.Contracts.Sessions.Operations;
using Atm.Domain.Accounts;
using Atm.Domain.Operations;
using Atm.Domain.Sessions;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Services;

public sealed class AdminService : IAdminService
{
    private readonly IPersistenceContext _context;
    private readonly ISystemPasswordProvider _passwordProvider;
    private readonly IClock _clock;
    private readonly SessionAuthorizer _authorizer;

    public AdminService(
        IPersistenceContext context,
        ISystemPasswordProvider passwordProvider,
        IClock clock,
        SessionAuthorizer authorizer)
    {
        _context = context;
        _passwordProvider = passwordProvider;
        _clock = clock;
        _authorizer = authorizer;
    }

    public CreateAdminSession.Response CreateAdminSession(CreateAdminSession.Request request)
    {
        if (_passwordProvider.IsValid(request.SystemPassword) is false)
            return new CreateAdminSession.Response.Unauthorized("Invalid system password");

        var key = new SessionKey(Guid.NewGuid());
        var session = new Session(key, SessionType.Admin, null);

        _context.Sessions.Add(session);

        var dto = new SessionDto(session.Key.Value, session.Type.ToString(), session.AccountNumber?.Value);
        return new CreateAdminSession.Response.Success(dto);
    }

    public CreateAccount.Response CreateAccount(CreateAccount.Request request)
    {
        SessionAuthorizer.AuthorizeAdminResult auth =
            _authorizer.AuthorizeAdmin(new SessionKey(request.AdminSessionKey));

        if (auth is SessionAuthorizer.AuthorizeAdminResult.Unauthorized u)
            return new CreateAccount.Response.Unauthorized(u.Message);

        try
        {
            var number = new AccountNumber(request.AccountNumber);
            var pin = new PinCode(request.PinCode);
            var initialBalance = new Money(request.InitialBalance);

            Account? existing = _context.Accounts.Find(number);
            if (existing is not null)
                return new CreateAccount.Response.Failure("Account already exists");

            var account = new Account(number, pin, initialBalance);
            _context.Accounts.Add(account);

            var operation = new OperationRecord(
                new OperationId(Guid.NewGuid()),
                number,
                OperationType.AccountCreated,
                initialBalance,
                account.Balance,
                _clock.Now);

            _context.Operations.Add(operation);

            return new CreateAccount.Response.Success(new AccountDto(account.Number.Value, account.Balance.Value));
        }
        catch (ArgumentException ex)
        {
            return new CreateAccount.Response.Failure(ex.Message);
        }
    }
}
