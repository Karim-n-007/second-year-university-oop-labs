using Itmo.ObjectOrientedProgramming.Lab2.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

public interface IMessageBroker
{
    void Notification(INotifications notification);

    void SendMessage(Message message);
}