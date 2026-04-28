using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class FormatterArchive : IArchive
{
    private readonly IFormatter _formatter;

    public int WriteTitleCallCount { get; private set; } = 0;

    public int WriteBodyCallCount { get; private set; } = 0;

    public FormatterArchive(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void SaveMessage(Message message)
    {
        _formatter.WriteTitle(message);
        WriteTitleCallCount++;

        _formatter.WriteBody(message);
        WriteBodyCallCount++;
    }
}