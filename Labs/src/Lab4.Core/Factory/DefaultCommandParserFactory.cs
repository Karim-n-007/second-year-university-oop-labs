using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers.CommandParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Factory;

public class DefaultCommandParserFactory : ICommandParserFactory
{
    public ICommandParserService CreateParser()
    {
        var head = new ConnectCommandParserLink();
        head.AddNext(new DisconnectCommandParserLink())
            .AddNext(new TreeGotoCommandParserLink())
            .AddNext(new TreeListCommandParserLink())
            .AddNext(new FileShowCommandParserLink())
            .AddNext(new FileMoveCommandParserLink())
            .AddNext(new FileCopyCommandParserLink())
            .AddNext(new FileDeleteCommandParserLink())
            .AddNext(new FileRenameCommandParserLink());

        return head;
    }
}