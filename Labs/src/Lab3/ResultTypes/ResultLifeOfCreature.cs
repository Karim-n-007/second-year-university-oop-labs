namespace Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

public abstract record ResultLifeOfCreature
{
    public sealed record CreatureWasDefeated : ResultLifeOfCreature;

    public sealed record CreatureStillAlive : ResultLifeOfCreature;
}