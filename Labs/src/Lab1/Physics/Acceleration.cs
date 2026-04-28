namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public class Acceleration
{
    private readonly double _value;

    public Acceleration(double acceleration)
    {
        _value = acceleration;
    }

    public double MultiplyBy(Precision right)
    {
        return _value * right.Value;
    }
}