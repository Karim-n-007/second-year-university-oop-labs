using Atm.Application.Abstractions.Persistence;
using Atm.Application.Contracts.Sessions;
using Atm.Application.Contracts.Sessions.Models;
using Atm.Application.Contracts.Sessions.Operations;
using Atm.Domain.Accounts;
using Atm.Domain.Sessions;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Services;

public sealed class SessionService : ISessionService
{
    private readonly IPersistenceContext _context;

    public SessionService(IPersistenceContext context)
    {
        _context = context;
    }

    public CreateUserSessionResponse CreateUser(CreateUserSessionRequest request)
    {
        try
        {
            var number = new AccountNumber(request.AccountNumber);
            Account? account = _context.Accounts.Find(number);

            if (account is null)
                return new CreateUserSessionResponse.Unauthorized("Invalid account number or pin");

            var pin = new PinCode(request.PinCode);
            if (account.VerifyPin(pin) is false)
                return new CreateUserSessionResponse.Unauthorized("Invalid account number or pin");

            var key = new SessionKey(Guid.NewGuid());
            var session = new Session(key, SessionType.User, number);

            _context.Sessions.Add(session);

            var dto = new SessionDto(session.Key.Value, session.Type.ToString(), session.AccountNumber?.Value);
            return new CreateUserSessionResponse.Success(dto);
        }
        catch (ArgumentException ex)
        {
            return new CreateUserSessionResponse.Failure(ex.Message);
        }
    }
}