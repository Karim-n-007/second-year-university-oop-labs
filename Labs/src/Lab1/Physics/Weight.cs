namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public class Weight
{
    public double Value { get; }

    public Weight(double value)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Weight must be greater than zero");
        }

        Value = value;
    }
}