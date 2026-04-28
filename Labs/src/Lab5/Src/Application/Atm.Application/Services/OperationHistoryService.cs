using Atm.Application.Abstractions.Persistence;
using Atm.Application.Authorization;
using Atm.Application.Contracts.Operations;
using Atm.Application.Contracts.Operations.Models;
using Atm.Application.Contracts.Operations.Operations;
using Atm.Domain.Operations;
using Atm.Domain.ValueObjects;

namespace Atm.Application.Services;

public sealed class OperationHistoryService : IOperationHistoryService
{
    private readonly IPersistenceContext _context;
    private readonly SessionAuthorizer _authorizer;

    public OperationHistoryService(IPersistenceContext context, SessionAuthorizer authorizer)
    {
        _context = context;
        _authorizer = authorizer;
    }

    public GetOperationHistory.Response GetHistory(GetOperationHistory.Request request)
    {
        SessionAuthorizer.AuthorizeUserResult auth = _authorizer.AuthorizeUser(new SessionKey(request.SessionKey));
        if (auth is SessionAuthorizer.AuthorizeUserResult.Unauthorized u)
            return new GetOperationHistory.Response.Unauthorized(u.Message);

        UserSessionPrincipal principal = ((SessionAuthorizer.AuthorizeUserResult.Success)auth).Principal;
        AccountNumber accountNumber = principal.AccountNumber;

        OperationRecord[] operations = _context.Operations.GetByAccount(accountNumber);

        var operationHistoryDto = new OperationDto[operations.Length];
        for (int i = 0; i < operations.Length; i++)
        {
            OperationRecord op = operations[i];
            operationHistoryDto[i] = new OperationDto(
                op.Id.Value,
                op.Type.ToString(),
                op.Amount.Value,
                op.BalanceAfter.Value,
                op.OccurredAt);
        }

        return new GetOperationHistory.Response.Success(operationHistoryDto);
    }
}