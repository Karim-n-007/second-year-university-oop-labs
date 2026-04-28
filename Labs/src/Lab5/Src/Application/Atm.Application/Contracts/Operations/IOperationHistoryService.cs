using Atm.Application.Contracts.Operations.Operations;

namespace Atm.Application.Contracts.Operations;

public interface IOperationHistoryService
{
    GetOperationHistory.Response GetHistory(GetOperationHistory.Request request);
}