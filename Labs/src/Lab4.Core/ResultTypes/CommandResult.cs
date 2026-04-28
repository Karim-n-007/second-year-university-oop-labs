namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record CommandResult
{
    public sealed record Success : CommandResult;

    public sealed record AlreadyConnected : CommandResult;

    public sealed record UnknownTypeOfFileSystem : CommandResult;

    public sealed record AlreadyDisconnected : CommandResult;

    public sealed record DisconnectedSuccess : CommandResult;

    public sealed record NotConnected : CommandResult;

    public sealed record UnsupportedMode : CommandResult;

    public sealed record FileNotFound : CommandResult;

    public sealed record UnknownException(IOException Exception) : CommandResult;
}