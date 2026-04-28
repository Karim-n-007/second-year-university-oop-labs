using Itmo.ObjectOrientedProgramming.Lab2.Extensions;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class User : IEndPoint
{
    public ResultOfReadingMessage ReadingMessage { get; private set; } = new ResultOfReadingMessage.WasNotRead();

    private readonly InBox _inBox = new();

    public int SendMessageCallCount { get; private set; } = 0;

    public ResultOfReadingMessage MarkMessageAsRead()
    {
        ReadingMessage = _inBox.MarkMessageAsRead();

        return ReadingMessage;
    }

    public void SendMessage(Message message)
    {
        _inBox.AddMessage(message);
        SendMessageCallCount++;
    }
}