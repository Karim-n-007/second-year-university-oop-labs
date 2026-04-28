using Itmo.ObjectOrientedProgramming.Lab2.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class AddresseUserSendAndLogMessageProxy : IAddresse
{
    public int SendAndLogMessageCallCount { get; private set; } = 0;

    private readonly IEndPoint _user;

    public Importance Importance { get; private set; } = new Importance.Low();

    public AddresseUserSendAndLogMessageProxy(IEndPoint user)
    {
        _user = user;
    }

    public void SendMessage(Message message)
    {
        if (message.Importance >= Importance)
        {
            _user.SendMessage(message);

            var logger = new WriteLogMessage(message);
            logger.LogMessage();

            SendAndLogMessageCallCount++;
        }
    }

    public void SetImportance(Importance importance)
    {
        Importance = importance;
    }
}