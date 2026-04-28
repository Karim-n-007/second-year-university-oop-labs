using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class FileCopyCommandParserLink : CommandParserLinkBase
{
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);

        if (parts.Count < 2)
            return CallNext(input);

        if (!string.Equals(parts[0], "file", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (!string.Equals(parts[1], "copy", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count == 2)
            return new CommandParsingResult.Failed("file copy: source path is not specified");

        if (parts.Count == 3)
            return new CommandParsingResult.Failed("file copy: destination path is not specified");

        if (parts.Count > 4)
            return new CommandParsingResult.Failed("file copy: too many parameters");

        string sourcePath = parts[2];
        string destinationPath = parts[3];

        var command = new FileCopy(sourcePath, destinationPath);
        return new CommandParsingResult.Success(command);
    }
}