using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class Connect : ICommand
{
    private readonly string _address;

    private readonly string _mode;

    public Connect(string address, string mode)
    {
        _address = address;
        _mode = string.IsNullOrWhiteSpace(mode) ? "local" : mode;
    }

    public CommandResult Execute(CommandContext context)
    {
        if (context.IsConnected)
            return new CommandResult.AlreadyConnected();

        if (_mode != "local")
            return new CommandResult.UnknownTypeOfFileSystem();

        context.FileSystem = new LocalFileSystem();
        context.AbsolutePath = _address;
        context.CurrentPath = "/";

        return new CommandResult.Success();
    }
}