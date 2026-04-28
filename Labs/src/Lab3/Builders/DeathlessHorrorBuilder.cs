using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

public class DeathlessHorrorBuilder : ICreatureBuilder
{
    public int Damage { get; private set; }

    public int Health { get; private set; }

    public DeathlessHorrorBuilder()
    {
        Damage = 4;
        Health = 4;
    }

    public ICreatureBuilder WithDamage(int attack)
    {
        Damage = attack;
        return this;
    }

    public ICreatureBuilder WithHealth(int health)
    {
        Health = health;
        return this;
    }

    public ICreature Build()
    {
        var creature = new DeathlessHorror(Damage, Health);

        return creature;
    }
}