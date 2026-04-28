using Itmo.ObjectOrientedProgramming.Lab2.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class InBox
{
    private readonly List<Message> _messages = new List<Message>();

    public ResultOfReadingMessage ReadingMessage { get; private set; }

    public InBox()
    {
        ReadingMessage = new ResultOfReadingMessage.WasNotRead();
    }

    public ResultOfReadingMessage MarkMessageAsRead()
    {
        if (ReadingMessage is ResultOfReadingMessage.WasRead)
        {
            ReadingMessage = new ResultOfReadingMessage.MessageHasAlreadyBeenRead();
            return new ResultOfReadingMessage.MessageHasAlreadyBeenRead();
        }

        ReadingMessage = new ResultOfReadingMessage.WasRead();
        return ReadingMessage;
    }

    public void AddMessage(Message message)
    {
        _messages.Add(message);
    }
}