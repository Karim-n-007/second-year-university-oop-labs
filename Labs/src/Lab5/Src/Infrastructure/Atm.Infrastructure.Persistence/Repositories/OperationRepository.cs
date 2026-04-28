using Atm.Application.Abstractions.Persistence.Repositories;
using Atm.Domain.Operations;
using Atm.Domain.ValueObjects;

namespace Atm.Infrastructure.Persistence.Repositories;

public sealed class OperationRepository : IOperationRepository
{
    private readonly PersistenceContext _context;

    public OperationRepository(PersistenceContext context)
    {
        _context = context;
    }

    public void Add(OperationRecord operation)
    {
        string key = operation.AccountNumber.Value;

        if (_context.OperationsStore.TryGetValue(key, out List<OperationRecord>? list) is false)
        {
            list = new List<OperationRecord>();
            _context.OperationsStore[key] = list;
        }

        list.Add(operation);
    }

    public OperationRecord[] GetByAccount(AccountNumber accountNumber)
    {
        return _context.OperationsStore.TryGetValue(accountNumber.Value, out List<OperationRecord>? list)
            ? list.ToArray()
            : [];
    }
}