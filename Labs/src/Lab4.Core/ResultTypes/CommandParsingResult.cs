using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record CommandParsingResult
{
    public sealed record Success(ICommand Command) : CommandParsingResult;

    public sealed record Failed(string ErrorMessage) : CommandParsingResult;

    public sealed record NotRecognized : CommandParsingResult;
}