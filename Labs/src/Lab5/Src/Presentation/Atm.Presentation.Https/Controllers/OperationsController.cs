using Atm.Application.Contracts.Operations.Operations;
using Microsoft.AspNetCore.Mvc;

namespace Atm.Presentation.Https.Controllers;

[ApiController]
[Route("operations")]
public sealed class OperationsController : ControllerBase
{
    private readonly Application.Contracts.Operations.IOperationHistoryService _historyService;

    public OperationsController(Application.Contracts.Operations.IOperationHistoryService historyService)
    {
        _historyService = historyService;
    }

    [HttpGet("history")]
    public IActionResult GetHistory([FromQuery] Guid sessionKey)
    {
        if (sessionKey == Guid.Empty)
            return BadRequest("sessionKey is required");

        GetOperationHistory.Response response =
            _historyService.GetHistory(
                new GetOperationHistory.Request(sessionKey));

        return response switch
        {
            GetOperationHistory.Response.Success s => Ok(s.Operations),
            GetOperationHistory.Response.Unauthorized u => Unauthorized(u.Message),
            GetOperationHistory.Response.Failure f => BadRequest(f.Message),
            _ => this.StatusCode(500),
        };
    }
}