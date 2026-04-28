namespace Atm.Presentation.Https.Models;

public sealed class WithdrawRequest
{
    public Guid SessionKey { get; set; }

    public decimal Amount { get; set; }
}