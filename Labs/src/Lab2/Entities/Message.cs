using Itmo.ObjectOrientedProgramming.Lab2.Extensions;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class Message
{
    public Title Title { get; }

    public Body Body { get; }

    public Importance Importance { get; }

    public Message(Title title, Body body, Importance importance)
    {
        Title = title;
        Body = body;
        Importance = importance;
    }
}