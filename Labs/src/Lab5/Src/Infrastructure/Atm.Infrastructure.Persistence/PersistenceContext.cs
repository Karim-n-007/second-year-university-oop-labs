using Atm.Application.Abstractions.Persistence;
using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Domain.Accounts;
using Atm.Domain.Operations;
using Atm.Domain.Sessions;
using Atm.Infrastructure.Persistence.Repositories;

namespace Atm.Infrastructure.Persistence;

public sealed class PersistenceContext : IPersistenceContext
{
    internal Dictionary<string, Account> AccountsStore { get; } = new();

    internal Dictionary<Guid, Session> SessionsStore { get; } = new();

    internal Dictionary<string, List<OperationRecord>> OperationsStore { get; } = new();

    public PersistenceContext()
    {
        Accounts = new AccountRepository(this);
        Sessions = new SessionRepository(this);
        Operations = new OperationRepository(this);
    }

    public IAccountRepository Accounts { get; }

    public ISessionRepository Sessions { get; }

    public IOperationRepository Operations { get; }
}