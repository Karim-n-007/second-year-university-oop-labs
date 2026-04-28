using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers;

public abstract class CommandParserLinkBase : ICommandParserLink
{
    private ICommandParserLink? _next;

    public abstract CommandParsingResult Parse(string input);

    public ICommandParserLink AddNext(ICommandParserLink link)
    {
        if (_next is null)
        {
            _next = link;
        }
        else
        {
            _next.AddNext(link);
        }

        return link;
    }

    protected CommandParsingResult CallNext(string input)
    {
        if (_next is null)
        {
            return new CommandParsingResult.NotRecognized();
        }

        return _next.Parse(input);
    }

    protected IReadOnlyList<string> SplitInput(string input)
    {
        return input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}