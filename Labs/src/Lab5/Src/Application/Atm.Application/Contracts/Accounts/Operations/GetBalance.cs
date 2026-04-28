namespace Atm.Application.Contracts.Accounts.Operations;

public class GetBalance
{
    public readonly record struct Request(Guid SessionKey);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(decimal Balance) : Response;

        public sealed record Unauthorized(string Message) : Response;

        public sealed record Failure(string Message) : Response;
    }
}