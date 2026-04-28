namespace Atm.Presentation.Https.Models;

public sealed class DepositRequest
{
    public Guid SessionKey { get; set; }

    public decimal Amount { get; set; }
}