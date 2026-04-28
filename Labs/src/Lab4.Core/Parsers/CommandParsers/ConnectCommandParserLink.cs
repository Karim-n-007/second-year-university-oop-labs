using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class ConnectCommandParserLink : CommandParserLinkBase
{
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);

        if (!string.Equals(parts[0], "connect", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count == 1)
            return new CommandParsingResult.Failed("connect: Address is not specified");

        string address = parts[1];
        string mode = "local";

        if (parts.Count >= 4 && string.Equals(parts[2], "-m", StringComparison.OrdinalIgnoreCase))
        {
            mode = parts[3];
        }

        var command = new Connect(address, mode);
        return new CommandParsingResult.Success(command);
    }
}