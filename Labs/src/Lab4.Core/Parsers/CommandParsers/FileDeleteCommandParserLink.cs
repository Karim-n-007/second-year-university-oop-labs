using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class FileDeleteCommandParserLink : CommandParserLinkBase
{
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);

        if (parts.Count < 2)
            return CallNext(input);

        if (!string.Equals(parts[0], "file", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (!string.Equals(parts[1], "delete", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count == 2)
            return new CommandParsingResult.Failed("file delete: path is not specified");

        if (parts.Count > 3)
            return new CommandParsingResult.Failed("file delete: too many parameters");

        string path = parts[2];
        var command = new FileDelete(path);
        return new CommandParsingResult.Success(command);
    }
}