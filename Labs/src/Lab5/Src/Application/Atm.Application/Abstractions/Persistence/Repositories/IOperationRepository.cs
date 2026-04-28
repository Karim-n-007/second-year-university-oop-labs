using Atm.Domain.Operations;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Abstractions.Persistence.Repositories;

public interface IOperationRepository
{
    void Add(OperationRecord operation);

    OperationRecord[] GetByAccount(AccountNumber accountNumber);
}