namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public abstract record Importance : IComparable<Importance>
{
    protected abstract int Level { get; }

    public sealed record Low : Importance
    {
        protected override int Level => 1;
    }

    public sealed record Medium : Importance
    {
        protected override int Level => 2;
    }

    public sealed record High : Importance
    {
        protected override int Level => 3;
    }

    public int CompareTo(Importance? other)
    {
        if (other is null)
        {
            return Level.CompareTo(0);
        }

        return Level.CompareTo(other.Level);
    }

    public static bool operator <=(Importance left, Importance right) => left.CompareTo(right) <= 0;

    public static bool operator >=(Importance left, Importance right) => left.CompareTo(right) >= 0;
}