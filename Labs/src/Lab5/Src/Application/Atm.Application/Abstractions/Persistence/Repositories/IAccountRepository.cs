using Atm.Domain.Accounts;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Abstractions.Persistence.Repositories;

public interface IAccountRepository
{
    Account Add(Account account);

    Account? Find(AccountNumber number);

    void Update(Account account);
}