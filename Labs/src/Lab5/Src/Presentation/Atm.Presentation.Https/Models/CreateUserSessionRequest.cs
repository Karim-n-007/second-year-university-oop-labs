namespace Atm.Presentation.Https.Models;

public sealed class CreateUserSessionRequest
{
    public string AccountNumber { get; set; } = string.Empty;

    public string PinCode { get; set; } = string.Empty;
}