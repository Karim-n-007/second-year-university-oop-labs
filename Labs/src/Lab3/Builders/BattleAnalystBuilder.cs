using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

public class BattleAnalystBuilder : ICreatureBuilder
{
    public int Damage { get; private set; }

    public int Health { get; private set; }

    public BattleAnalystBuilder()
    {
        Damage = 2;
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
        var creature = new BattleAnalyst(Damage, Health);

        return creature;
    }
}