using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class ConsoleFormatter : IFormatter
{
    public void WriteBody(Message message)
    {
        Console.WriteLine(message.Body);
    }

    public void WriteTitle(Message message)
    {
        Console.WriteLine(message.Title);
    }
}