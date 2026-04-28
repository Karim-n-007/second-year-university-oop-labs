using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class FileRenameCommandParserLink : CommandParserLinkBase
{
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);

        if (parts.Count < 2)
            return CallNext(input);

        if (!string.Equals(parts[0], "file", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (!string.Equals(parts[1], "rename", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count < 4)
            return new CommandParsingResult.Failed("file rename: path or name is not specified");

        if (parts.Count > 4)
            return new CommandParsingResult.Failed("file rename: too many parameters");

        string path = parts[2];
        string name = parts[3];

        var command = new FileRename(path, name);
        return new CommandParsingResult.Success(command);
    }
}