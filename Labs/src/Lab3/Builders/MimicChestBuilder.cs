using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

public class MimicChestBuilder : ICreatureBuilder
{
    public int Damage { get; private set; }

    public int Health { get; private set; }

    public MimicChestBuilder()
    {
        Damage = 1;
        Health = 1;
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
        var creature = new MimicChest(Damage, Health);

        return creature;
    }
}