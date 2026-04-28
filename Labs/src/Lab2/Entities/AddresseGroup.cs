using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class AddresseGroup : IAddresse
{
    private readonly IReadOnlyCollection<IAddresse> _addresses;

    public Importance Importance { get; private set; } = new Importance.Low();

    public AddresseGroup(IReadOnlyCollection<IAddresse> addresses)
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
            }
        }
    }

    public void SetImportance(Importance importance)
    {
        Importance = importance;
    }
}