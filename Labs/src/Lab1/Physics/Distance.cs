namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public class Distance : IEquatable<Distance>
{
    private const double Tolerance = double.Epsilon;

    private readonly double _value;

    public Distance(double distance)
    {
        _value = distance;
    }

    public static bool operator ==(Distance left, Distance right) => left.Equals(right);

    public static bool operator !=(Distance left, Distance right) => !left.Equals(right);

    public static bool operator >(Distance left, Distance right) => left._value > right._value;

    public static bool operator <(Distance left, Distance right) => left._value < right._value;

    public static bool operator <=(Distance left, Distance right) => (left < right) || (left == right);

    public static bool operator >=(Distance left, Distance right) => (left > right) || (left == right);

    public static Distance operator +(Distance left, Distance right) => new(left._value + right._value);

    public override bool Equals(object? obj)
    {
        if (obj is Distance distance)
        {
            return Math.Abs(distance._value - _value) < Tolerance;
        }

        return false;
    }

    public bool Equals(Distance? other)
    {
        return _value.Equals(other?._value);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }
}