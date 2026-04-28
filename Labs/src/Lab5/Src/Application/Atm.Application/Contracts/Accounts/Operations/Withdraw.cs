using Atm.Application.Contracts.Accounts.Models;

namespace Atm.Application.Contracts.Accounts.Operations;

public class Withdraw
{
    public readonly record struct Request(Guid SessionKey, decimal Amount);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(AccountDto Account) : Response;

        public sealed record Unauthorized(string Message) : Response;

        public sealed record Failure(string Message) : Response;
    }
}