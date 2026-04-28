namespace Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

public abstract record ResultOfFight
{
    public sealed record FirstPlayerWin : ResultOfFight;

    public sealed record SecondPlayerWin : ResultOfFight;

    public sealed record Draw : ResultOfFight;
}