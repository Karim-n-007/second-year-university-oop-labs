using Itmo.ObjectOrientedProgramming.Lab2.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Extensions;
using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class MessageBrokerTests
{
    [Fact]
    public void StatusShouldBeNotReadWhenUserGetMessage()
    {
        var message = new Message(new Title("FirstMessage"), new Body("Hello World!"), new Importance.Low());
        var user = new User();
        user.SendMessage(message);

        Assert.IsType<ResultOfReadingMessage.WasNotRead>(user.ReadingMessage);
    }

    [Fact]
    public void StatusShouldBeReadWhenUserSetStatusToRead()
    {
        var message = new Message(new Title("FirstMessage"), new Body("Hello World!"), new Importance.Low());
        var user = new User();
        user.SendMessage(message);

        ResultOfReadingMessage resultOfReadingMessage = user.MarkMessageAsRead();

        Assert.IsType<ResultOfReadingMessage.WasRead>(resultOfReadingMessage);
    }

    [Fact]
    public void StatusShouldBeAlreadyWasReadWhenUserSetStatusToReadWhenMessageHasAlreadyBeenRead()
    {
        var message = new Message(new Title("FirstMessage"), new Body("Hello World!"), new Importance.Low());
        var user = new User();
        user.SendMessage(message);

        user.MarkMessageAsRead();
        ResultOfReadingMessage resultOfReadingMessage = user.MarkMessageAsRead();

        Assert.IsType<ResultOfReadingMessage.MessageHasAlreadyBeenRead>(resultOfReadingMessage);
    }

    [Fact]
    public void MessageShouldNotReachRecipientWhenItsImportanceIsLowerThanTheRecipientImportance()
    {
        var message = new Message(new Title("FirstMessage"), new Body("Hello World!"), new Importance.Low());
        var user = new User();
        user.SendMessage(message);

        var addresseUser = new AddresseUser(user);

        addresseUser.SetImportance(new Importance.Medium());
        addresseUser.SendMessage(message);

        Assert.Equal(0, addresseUser.SendMessageCallCount);
    }

    [Fact]
    public void ShouldWriteLogWhenCallSendAndLogMessage()
    {
        var message = new Message(new Title("FirstMessage"), new Body("Hello World!"), new Importance.Low());
        var user = new User();
        user.SendMessage(message);

        var addresseUser = new AddresseUserSendAndLogMessageProxy(user);

        addresseUser.SendMessage(message);

        Assert.Equal(1, addresseUser.SendAndLogMessageCallCount);
    }

    [Fact]
    public void ShouldWriteTitleAndBodyWhenSendAndLogMessage()
    {
        var message = new Message(new Title("FirstMessage"), new Body("Hello World!"), new Importance.Low());
        var consoleFormatter = new ConsoleFormatter();
        var formatterArchive = new FormatterArchive(consoleFormatter);

        formatterArchive.SaveMessage(message);

        Assert.Equal(1, formatterArchive.WriteTitleCallCount);
        Assert.Equal(1, formatterArchive.WriteBodyCallCount);
    }

    [Fact]
    public void UserShouldReceiveOnlyOneMessageAfterSendingTwo()
    {
        var message = new Message(new Title("FirstMessage"), new Body("Hello World!"), new Importance.Medium());
        var user = new User();

        var addresseUser1 = new AddresseUser(user);
        var addresseUser2 = new AddresseUser(user);

        addresseUser1.SetImportance(new Importance.Medium());
        addresseUser2.SetImportance(new Importance.High());

        addresseUser1.SendMessage(message);
        addresseUser2.SendMessage(message);

        Assert.Equal(1, user.SendMessageCallCount);
    }
}