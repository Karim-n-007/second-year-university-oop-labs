using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class FileMoveCommandParserLink : CommandParserLinkBase
{
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);

        if (parts.Count < 2)
            return CallNext(input);

        if (!string.Equals(parts[0], "file", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (!string.Equals(parts[1], "move", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count == 2)
            return new CommandParsingResult.Failed("file move: source path is not specified");

        if (parts.Count == 3)
            return new CommandParsingResult.Failed("file move: destination path is not specified");

        if (parts.Count > 4)
            return new CommandParsingResult.Failed("file move: too many parameters");

        string sourcePath = parts[2];
        string destinationPath = parts[3];

        var command = new FileMove(sourcePath, destinationPath);
        return new CommandParsingResult.Success(command);
    }
}