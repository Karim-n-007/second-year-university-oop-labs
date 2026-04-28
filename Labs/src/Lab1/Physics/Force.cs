namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public class Force
{
    private readonly double _value;

    public Force(double value)
    {
        _value = value;
    }

    public static bool operator >(Force left, Force right) => left._value > right._value;

    public static bool operator <(Force left, Force right) => left._value < right._value;

    public static Force operator -(Force left, Force right) => new(left._value - right._value);

    public Acceleration CalculateAcceleration(Weight weight)
    {
        return new Acceleration(_value / weight.Value);
    }
}