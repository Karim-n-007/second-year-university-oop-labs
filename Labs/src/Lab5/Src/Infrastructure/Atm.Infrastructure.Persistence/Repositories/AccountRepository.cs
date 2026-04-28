using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Domain.Accounts;
using Atm.Domain.ValueObjects;

namespace Atm.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private readonly PersistenceContext _context;

    public AccountRepository(PersistenceContext context)
    {
        _context = context;
    }

    public Account Add(Account account)
    {
        _context.AccountsStore[account.Number.Value] = account;
        return account;
    }

    public Account? Find(AccountNumber number)
    {
        _context.AccountsStore.TryGetValue(number.Value, out Account? account);
        return account;
    }

    public void Update(Account account)
    {
        _context.AccountsStore[account.Number.Value] = account;
    }
}