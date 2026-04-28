using Atm.Presentation.Https.Models;
using Microsoft.AspNetCore.Mvc;

namespace Atm.Presentation.Https.Controllers;

[ApiController]
[Route("sessions")]
public sealed class SessionsController : ControllerBase
{
    private readonly Application.Contracts.Sessions.ISessionService _sessionService;

    public SessionsController(Application.Contracts.Sessions.ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("user")]
    public IActionResult CreateUser([FromBody] CreateUserSessionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.AccountNumber) || string.IsNullOrWhiteSpace(request.PinCode))
            return BadRequest("AccountNumber and PinCode are required");

        Application.Contracts.Sessions.Operations.CreateUserSessionResponse response = _sessionService.CreateUser(
                new Application.Contracts.Sessions.Operations.CreateUserSessionRequest(
                    request.AccountNumber,
                    request.PinCode));

        if (response is Application.Contracts.Sessions.Operations.CreateUserSessionResponse.Success s)
            return Ok(s.Session);

        if (response is Application.Contracts.Sessions.Operations.CreateUserSessionResponse.Unauthorized u)
            return Unauthorized(u.Message);

        var f = (Application.Contracts.Sessions.Operations.CreateUserSessionResponse.Failure)response;

        return BadRequest(f.Message);
    }
}