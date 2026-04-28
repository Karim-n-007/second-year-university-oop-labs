using Atm.Application.Abstractions.Persistence;
using Atm.Domain.Sessions;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Authorization;

public sealed class SessionAuthorizer
{
    private readonly IPersistenceContext _context;

    public SessionAuthorizer(IPersistenceContext context)
    {
        _context = context;
    }

    public AuthorizeAdminResult AuthorizeAdmin(SessionKey key)
    {
        Session? session = _context.Sessions.Find(key);
        if (session is null)
            return new AuthorizeAdminResult.Unauthorized("Session not found");

        if (session.Type != SessionType.Admin)
            return new AuthorizeAdminResult.Unauthorized("Admin session required");

        return new AuthorizeAdminResult.Success(new AdminSessionPrincipal(session.Key));
    }

    public AuthorizeUserResult AuthorizeUser(SessionKey key)
    {
        Session? session = _context.Sessions.Find(key);
        if (session is null)
            return new AuthorizeUserResult.Unauthorized("Session not found");

        if (session.Type != SessionType.User)
            return new AuthorizeUserResult.Unauthorized("User session required");

        if (session.AccountNumber is null)
            return new AuthorizeUserResult.Unauthorized("Session has no account");

        return new AuthorizeUserResult.Success(
            new UserSessionPrincipal(session.Key, session.AccountNumber));
    }

    public abstract record AuthorizeAdminResult
    {
        private AuthorizeAdminResult() { }

        public sealed record Success(AdminSessionPrincipal Principal) : AuthorizeAdminResult;

        public sealed record Unauthorized(string Message) : AuthorizeAdminResult;
    }

    public abstract record AuthorizeUserResult
    {
        private AuthorizeUserResult() { }

        public sealed record Success(UserSessionPrincipal Principal) : AuthorizeUserResult;

        public sealed record Unauthorized(string Message) : AuthorizeUserResult;
    }
}