using Atm.Application.Contracts.Accounts.Models;

namespace Atm.Application.Contracts.Accounts.Operations;

public class CreateAccount
{
    public readonly record struct Request(Guid AdminSessionKey, string AccountNumber, string PinCode, decimal InitialBalance);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(AccountDto Account) : Response;

        public sealed record Unauthorized(string Message) : Response;

        public sealed record Failure(string Message) : Response;
    }
}