using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Domain.Sessions;
using Atm.Domain.ValueObjects;

namespace Atm.Infrastructure.Persistence.Repositories;

public sealed class SessionRepository : ISessionRepository
{
    private readonly PersistenceContext _context;

    public SessionRepository(PersistenceContext context)
    {
        _context = context;
    }

    public void Add(Session session)
    {
        _context.SessionsStore[session.Key.Value] = session;
    }

    public Session? Find(SessionKey key)
    {
        _context.SessionsStore.TryGetValue(key.Value, out Session? session);
        return session;
    }
}