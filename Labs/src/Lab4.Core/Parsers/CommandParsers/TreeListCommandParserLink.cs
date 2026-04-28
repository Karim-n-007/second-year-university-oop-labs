using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

public class TreeListCommandParserLink : CommandParserLinkBase
{
    public override CommandParsingResult Parse(string input)
    {
        IReadOnlyList<string> parts = SplitInput(input);
        int depth = 1;

        if (parts.Count < 2)
            return CallNext(input);

        if (!string.Equals(parts[0], "tree", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (!string.Equals(parts[1], "list", StringComparison.OrdinalIgnoreCase))
            return CallNext(input);

        if (parts.Count == 2)
        {
            var command = new TreeList(depth);
            return new CommandParsingResult.Success(command);
        }

        if (parts.Count == 3)
        {
            return new CommandParsingResult.Failed("tree list: you need to specify depth");
        }

        if (parts.Count == 4 && parts[2] != "-d")
        {
            return new CommandParsingResult.Failed("tree list: third parameter must be '-d'");
        }

        if (parts.Count > 4)
        {
            return new CommandParsingResult.Failed("tree list: more than four parameters");
        }

        bool isParsed = int.TryParse(parts[3], out depth);
        if (!isParsed)
        {
            return new CommandParsingResult.Failed("tree list: invalid depth");
        }

        return new CommandParsingResult.Success(new TreeList(depth));
    }
}