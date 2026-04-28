using Itmo.ObjectOrientedProgramming.Lab2.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class AddresseGroupSendAndLogMessageProxy : IAddresse
{
    public int SaveAndLogMessageCallCount { get; private set; } = 0;

    public Importance Importance { get; private set; } = new Importance.Low();

    private readonly IReadOnlyCollection<IAddresse> _addresses;

    public AddresseGroupSendAndLogMessageProxy(IReadOnlyCollection<IAddresse> addresses, AddresseGroup addresseGroup)
    {
        _addresses = addresses;
    }

    public void SendMessage(Message message)
    {
        foreach (IAddresse address in _addresses)
        {
            if (message.Importance >= Importance)
            {
                address.SendMessage(message);
                var logger = new WriteLogMessage(message);
                logger.LogMessage();

                SaveAndLogMessageCallCount++;
            }
        }
    }

    public void SetImportance(Importance importance)
    {
        Importance = importance;
    }
}