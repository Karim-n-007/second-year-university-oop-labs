namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public abstract record ResultOfReadingMessage
{
    public sealed record WasRead : ResultOfReadingMessage;

    public sealed record WasNotRead : ResultOfReadingMessage;

    public sealed record MessageHasAlreadyBeenRead : ResultOfReadingMessage;
}