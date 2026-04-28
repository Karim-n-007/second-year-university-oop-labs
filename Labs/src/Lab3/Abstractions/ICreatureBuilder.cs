namespace Itmo.ObjectOrientedProgramming.Lab3.Abstractions;

public interface ICreatureBuilder
{
    ICreatureBuilder WithDamage(int attack);

    ICreatureBuilder WithHealth(int health);

    ICreature Build();
}
