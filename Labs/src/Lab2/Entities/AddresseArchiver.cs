using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class AddresseArchiver : IAddresse
{
    private readonly IArchive _archive;

    public int SendMessageCallCount { get; private set; } = 0;

    public Importance Importance { get; private set; } = new Importance.Low();

    public AddresseArchiver(IArchive archive)
    {
        _archive = archive;
    }

    public void SendMessage(Message message)
    {
        if (message.Importance >= Importance)
        {
            _archive.SaveMessage(message);
            SendMessageCallCount++;
        }
    }

    public void SetImportance(Importance importance)
    {
        Importance = importance;
    }
}