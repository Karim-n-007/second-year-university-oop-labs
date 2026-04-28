using Itmo.ObjectOrientedProgramming.Lab2.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class AddresseNotificationSystemSendAndLogMessageProxy : IAddresse
{
    public int SaveAndLogMessageCallCount { get; private set; } = 0;

    private readonly IReadOnlyCollection<string> _suspiciousWords;

    public AddresseNotificationSystemSendAndLogMessageProxy(IReadOnlyCollection<string> suspiciousWords)
    {
        _suspiciousWords = suspiciousWords;
    }

    public Importance Importance { get; private set; } = new Importance.Low();

    public void SendMessage(Message message)
    {
        if (_suspiciousWords.Contains(message.Body.Text) && message.Importance >= Importance)
        {
            var notification = new TextNotification("Подозрительный текст");
            notification.Notification();

            ILogger logger = new WriteLogMessage(message);

            SaveAndLogMessageCallCount++;
        }
    }

    public void SetImportance(Importance importance)
    {
        Importance = importance;
    }
}