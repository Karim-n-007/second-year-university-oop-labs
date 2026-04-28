using Atm.Domain.Sessions;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Abstractions.Persistence.Repositories;

public interface ISessionRepository
{
    void Add(Session session);

    Session? Find(SessionKey key);
}