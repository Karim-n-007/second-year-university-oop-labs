using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class TreeGotoCommandParserLink : CommandParserLinkBase
{
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);

        if (parts.Count < 2)
            return CallNext(input);

        if (!string.Equals(parts[0], "tree", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (!string.Equals(parts[1], "goto", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count == 2)
            return new CommandParsingResult.Failed("tree goto: path is not specified");

        string path = string.Join(' ', parts.Skip(2));

        var command = new TreeGoto(path);
        return new CommandParsingResult.Success(command);
    }
}