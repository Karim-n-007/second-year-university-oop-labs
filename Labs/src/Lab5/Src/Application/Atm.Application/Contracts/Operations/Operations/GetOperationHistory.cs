using Atm.Application.Contracts.Operations.Models;

namespace Atm.Application.Contracts.Operations.Operations;

public class GetOperationHistory
{
    public readonly record struct Request(Guid SessionKey);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(OperationDto[] Operations) : Response;

        public sealed record Unauthorized(string Message) : Response;

        public sealed record Failure(string Message) : Response;
    }
}