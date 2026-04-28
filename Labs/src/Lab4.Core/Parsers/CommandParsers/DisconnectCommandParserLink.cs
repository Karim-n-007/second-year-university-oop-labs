using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class DisconnectCommandParserLink : CommandParserLinkBase
{
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);

        if (!string.Equals(parts[0], "disconnect", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count > 1)
            return new CommandParsingResult.Failed("disconnect: does not take parameters");

        var command = new Disconnect();
        return new CommandParsingResult.Success(command);
    }
}