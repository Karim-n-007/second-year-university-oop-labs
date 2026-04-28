using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Entities;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

public class AmuletMasterBuilder : ICreatureBuilder
{
    public int Damage { get; private set; }

    public int Health { get; private set; }

    public AmuletMasterBuilder()
    {
        Damage = 5;
        Health = 2;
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
        ICreature creature = new AmuletMaster(Damage, Health);
        creature = new DoubleAttackModifier(creature);
        creature = new MagicShieldModifier(creature);

        return creature;
    }
}
