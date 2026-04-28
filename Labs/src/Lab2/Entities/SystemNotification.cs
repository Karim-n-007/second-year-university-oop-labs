using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class SystemNotification : IMessageBroker
{
    private readonly IAddresse _addresse;

    public SystemNotification(IAddresse addresse)
    {
        _addresse = addresse;
    }

    public void Notification(INotifications notification)
    {
        notification.Notification();
    }

    public void SendMessage(Message message)
    {
        _addresse.SendMessage(message);
    }
}