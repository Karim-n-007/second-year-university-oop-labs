using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class WriteLogMessage : ILogger
{
    private readonly Message _message;

    public WriteLogMessage(Message message)
    {
        _message = message;
    }

    public void LogMessage()
    {
        DateTime now = DateTime.Now;
        Console.WriteLine($"{now} {_message.Body}");
    }
}