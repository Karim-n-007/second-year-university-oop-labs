using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class AddresseNotificationSystem : IAddresse
{
    private readonly IReadOnlyCollection<string> _suspiciousWords = ["ложка"];

    public int SendMessageCallCount { get; private set; } = 0;

    public Importance Importance { get; private set; } = new Importance.Low();

    public void SendMessage(Message message)
    {
        if (_suspiciousWords.Contains(message.Body.Text) && message.Importance >= Importance)
        {
            var notification = new TextNotification("Подозрительный текст");
            notification.Notification();

            SendMessageCallCount++;
        }
    }

    public void SetImportance(Importance importance)
    {
        Importance = importance;
    }
}