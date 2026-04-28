namespace Atm.Presentation.Https.Models;

public sealed class CreateAccountRequest
{
    public Guid AdminSessionKey { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    public string PinCode { get; set; } = string.Empty;

    public decimal InitialBalance { get; set; }
}