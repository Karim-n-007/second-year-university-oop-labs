using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class TextNotification : INotifications
{
    private readonly string _message;

    public TextNotification(string message)
    {
        _message = message;
    }

    public void Notification()
    {
        Console.WriteLine(_message);
    }
}