using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.ResolvePathStrategy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeGoto : ICommand
{
    private readonly string _path;

    public TreeGoto(string path)
    {
        _path = path;
    }

    public CommandResult Execute(CommandContext context)
    {
        if (!context.IsConnected)
            return new CommandResult.NotConnected();

        string currentPath = context.CurrentPath;
        var resolvePath = new ResolvePath(currentPath, _path);
        string newPath = resolvePath.ResolveLocalPath();

        context.CurrentPath = newPath;

        return new CommandResult.Success();
    }
}