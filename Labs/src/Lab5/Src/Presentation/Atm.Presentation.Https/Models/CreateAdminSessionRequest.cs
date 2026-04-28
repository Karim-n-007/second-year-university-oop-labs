namespace Atm.Presentation.Https.Models;

public sealed class CreateAdminSessionRequest
{
    public string SystemPassword { get; set; } = string.Empty;
}