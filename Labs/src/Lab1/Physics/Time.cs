namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public class Time
{
    private readonly double _value;

    public Time(double time)
    {
        if (time < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(time), "Time must be greater than or equal to 0.");
        }

        _value = time;
    }

    public static Time operator +(Time left, Time right) => new(left._value + right._value);

    public static Time operator +(Time left, Precision precision) => new(left._value + precision.Value);
}