using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class Disconnect : ICommand
{
    public CommandResult Execute(CommandContext context)
    {
        if (!context.IsConnected)
            return new CommandResult.AlreadyDisconnected();

        context.FileSystem = null;
        context.AbsolutePath = string.Empty;
        context.CurrentPath = "/";

        return new CommandResult.DisconnectedSuccess();
    }
}