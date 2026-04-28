using Microsoft.AspNetCore.Mvc;

namespace Atm.Presentation.Https.Controllers;

[ApiController]
[Route("account")]
public sealed class AccountController : ControllerBase
{
    private readonly Application.Contracts.Accounts.IAccountService _accountService;

    public AccountController(Application.Contracts.Accounts.IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet("balance")]
    public IActionResult GetBalance(
        [FromQuery] Guid sessionKey)
    {
        if (sessionKey == Guid.Empty)
            return BadRequest("sessionKey is required");

        Application.Contracts.Accounts.Operations.GetBalance.Response response =
            _accountService.GetBalance(
                new Application.Contracts.Accounts.Operations.GetBalance.Request(sessionKey));

        if (response is Application.Contracts.Accounts.Operations.GetBalance.Response.Success s)
            return Ok(new { s.Balance });

        if (response is Application.Contracts.Accounts.Operations.GetBalance.Response.Unauthorized u)
            return Unauthorized(u.Message);

        var f = (Application.Contracts.Accounts.Operations.GetBalance.Response.Failure)response;

        return BadRequest(f.Message);
    }

    [HttpPost("deposit")]
    public IActionResult Deposit(
        [FromBody] Models.DepositRequest request)
    {
        if (request.SessionKey == Guid.Empty)
            return BadRequest("SessionKey is required");

        Application.Contracts.Accounts.Operations.Deposit.Response response =
            _accountService.Deposit(
                new Application.Contracts.Accounts.Operations.Deposit.Request(request.SessionKey, request.Amount));

        if (response is Application.Contracts.Accounts.Operations.Deposit.Response.Success s)
            return Ok(s.Account);

        if (response is Application.Contracts.Accounts.Operations.Deposit.Response.Unauthorized u)
            return Unauthorized(u.Message);

        var f = (Application.Contracts.Accounts.Operations.Deposit.Response.Failure)response;

        return BadRequest(f.Message);
    }

    [HttpPost("withdraw")]
    public IActionResult Withdraw(
        [FromBody] Models.WithdrawRequest request)
    {
        if (request.SessionKey == Guid.Empty)
            return BadRequest("SessionKey is required");

        Application.Contracts.Accounts.Operations.Withdraw.Response response =
            _accountService.Withdraw(
                new Application.Contracts.Accounts.Operations.Withdraw.Request(request.SessionKey, request.Amount));

        if (response is Application.Contracts.Accounts.Operations.Withdraw.Response.Success s)
            return Ok(s.Account);

        if (response is Application.Contracts.Accounts.Operations.Withdraw.Response.Unauthorized u)
            return Unauthorized(u.Message);

        var f = (Application.Contracts.Accounts.Operations.Withdraw.Response.Failure)response;

        return BadRequest(f.Message);
    }
}