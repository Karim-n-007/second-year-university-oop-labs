using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Entities;

public class FileFormatter : IFormatter
{
    private readonly string _filePath = "src/Lab2/Output/OutFormatter.txt";

    public void WriteBody(Message message)
    {
        var writer = new StreamWriter(_filePath, false);
        writer.Write(message);
    }

    public void WriteTitle(Message message)
    {
        var writer = new StreamWriter(_filePath, false);
        writer.Write(message);
        writer.Close();
    }
}