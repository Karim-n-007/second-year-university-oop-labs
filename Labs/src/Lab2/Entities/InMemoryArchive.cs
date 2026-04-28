using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class InMemoryArchive : IArchive
{
    private readonly List<Message> _messages = new List<Message>();

    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    public void SaveMessage(Message message)
    {
        _messages.Add(message);
    }
}