using Itmo.ObjectOrientedProgramming.Lab2.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class SystemNotificationSendAndLogMessageProxy : IMessageBroker
{
    private readonly IAddresse _addresse;

    public SystemNotificationSendAndLogMessageProxy(IAddresse addresse)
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

        var logger = new WriteLogMessage(message);
        logger.LogMessage();
    }
}