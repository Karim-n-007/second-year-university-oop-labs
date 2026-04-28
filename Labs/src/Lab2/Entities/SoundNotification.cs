using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class SoundNotification : INotifications
{
    public void Notification()
    {
        Console.Beep();
    }
}