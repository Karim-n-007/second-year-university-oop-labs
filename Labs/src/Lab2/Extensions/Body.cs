namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class Body
{
    public string Text { get; }

    public Body(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Body cannot be null or whitespace.", nameof(body));
        }

        Text = body;
    }
}