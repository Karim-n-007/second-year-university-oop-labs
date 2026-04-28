using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

public class EvilFighterBuilder : ICreatureBuilder
{
    public int Damage { get; private set; }

    public int Health { get; private set; }

    public EvilFighterBuilder()
    {
        Damage = 1;
        Health = 6;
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
        var creature = new EvilFighter(Damage, Health);

        return creature;
    }
}