using Microsoft.AspNetCore.Mvc;

namespace Atm.Presentation.Https.Controllers;

[ApiController]
[Route("admin")]
public sealed class AdminController : ControllerBase
{
    private readonly Application.Contracts.Admin.IAdminService _adminService;

    public AdminController(Application.Contracts.Admin.IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpPost("session")]
    public IActionResult CreateAdminSession([FromBody] Models.CreateAdminSessionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SystemPassword))
            return BadRequest("SystemPassword is required");

        Application.Contracts.Sessions.Operations.CreateAdminSession.Response response =
            _adminService.CreateAdminSession(
                new Application.Contracts.Sessions.Operations.CreateAdminSession.Request(request.SystemPassword));

        if (response is Application.Contracts.Sessions.Operations.CreateAdminSession.Response.Success s)
            return Ok(s.Session);

        if (response is Application.Contracts.Sessions.Operations.CreateAdminSession.Response.Unauthorized u)
            return Unauthorized(u.Message);

        var f = (Application.Contracts.Sessions.Operations.CreateAdminSession.Response.Failure)response;

        return BadRequest(f.Message);
    }

    [HttpPost("account")]
    public IActionResult CreateAccount([FromBody] Models.CreateAccountRequest request)
    {
        if (request.AdminSessionKey == Guid.Empty)
            return BadRequest("AdminSessionKey is required");

        if (string.IsNullOrWhiteSpace(request.AccountNumber) || string.IsNullOrWhiteSpace(request.PinCode))
            return BadRequest("AccountNumber and PinCode are required");

        Application.Contracts.Accounts.Operations.CreateAccount.Response response =
            _adminService.CreateAccount(
                new Application.Contracts.Accounts.Operations.CreateAccount.Request(
                    request.AdminSessionKey,
                    request.AccountNumber,
                    request.PinCode,
                    request.InitialBalance));

        if (response is Application.Contracts.Accounts.Operations.CreateAccount.Response.Success s)
            return Ok(s.Account);

        if (response is Application.Contracts.Accounts.Operations.CreateAccount.Response.Unauthorized u)
            return Unauthorized(u.Message);

        var f = (Application.Contracts.Accounts.Operations.CreateAccount.Response.Failure)response;

        return BadRequest(f.Message);
    }
}
