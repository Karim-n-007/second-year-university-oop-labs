using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class AddresseUser : IAddresse
{
    private readonly IEndPoint _user;

    public int SendMessageCallCount { get; private set; } = 0;

    public int SendAndLogMessageCallCount { get; private set; } = 0;

    public Importance Importance { get; private set; } = new Importance.Low();

    public AddresseUser(IEndPoint user)
    {
        _user = user;
    }

    public void SendMessage(Message message)
    {
        if (message.Importance >= Importance)
        {
            SendMessageToUser(message);
            SendMessageCallCount++;
        }
    }

    public void SetImportance(Importance importance)
    {
        Importance = importance;
    }

    private void SendMessageToUser(Message message)
    {
        _user.SendMessage(message);
    }
}