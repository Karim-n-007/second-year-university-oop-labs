namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class Title
{
    public string Name { get; }

    public Title(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be null or whitespace.", nameof(title));
        }

        Name = title;
    }
}