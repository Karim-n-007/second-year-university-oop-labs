using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class Topic : IEndPoint
{
    public string Name { get; } = string.Empty;

    private readonly IAddresse _address;

    public Topic(string name, IAddresse address)
    {
        Name = name;
        _address = address;
    }

    public void SendMessage(Message message)
    {
        _address.SendMessage(message);
    }
}