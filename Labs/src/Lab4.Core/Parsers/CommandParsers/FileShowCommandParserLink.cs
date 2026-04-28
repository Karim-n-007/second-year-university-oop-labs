using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class FileShowCommandParserLink : CommandParserLinkBase
{
    // file show [Path] {-m Mode}
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);

        if (parts.Count < 2)
            return CallNext(input);

        if (!string.Equals(parts[0], "file", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (!string.Equals(parts[1], "show", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count == 2)
            return new CommandParsingResult.Failed("file show: path is not specified");

        string path = parts[2];
        string mode = "console";

        if (parts.Count == 3)
        {
            var command = new FileShow(path, mode);
            return new CommandParsingResult.Success(command);
        }

        if (parts.Count == 4)
            return new CommandParsingResult.Failed("file show: mode is not specified");

        if (parts.Count == 5)
        {
            if (!string.Equals(parts[3], "-m", StringComparison.OrdinalIgnoreCase))
                return new CommandParsingResult.Failed("file show: mode is not supported");
        }

        var commandFileShow = new FileShow(path, mode);
        return new CommandParsingResult.Success(commandFileShow);
    }
}