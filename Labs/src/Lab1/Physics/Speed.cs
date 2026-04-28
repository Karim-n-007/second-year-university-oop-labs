namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public class Speed
{
    public double Value { get; }

    public Speed(double speed)
    {
        Value = speed;
    }

    public static bool operator >(Speed left, Speed right) => left.Value > right.Value;

    public static bool operator <(Speed left, Speed right) => left.Value < right.Value;

    public Speed CalculateSpeed(Acceleration acceleration, Precision precision)
    {
        return new Speed(Value + acceleration.MultiplyBy(precision));
    }
}