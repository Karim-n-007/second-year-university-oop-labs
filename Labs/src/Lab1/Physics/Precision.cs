namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public class Precision
{
    public double Value { get; }

    public Precision(double value)
    {
        if (value <= 0)
        {
            throw new ArgumentException("Precision value must be positive", nameof(value));
        }

        Value = value;
    }
}