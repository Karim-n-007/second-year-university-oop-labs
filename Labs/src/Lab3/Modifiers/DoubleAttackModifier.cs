using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class DoubleAttackModifier : ICreature
{
    public ICreature Creature { get; }

    public int Damage
    {
        get => Creature.Damage;
        set => Creature.Damage = value;
    }

    public int Health
    {
        get => Creature.Health;
        set => Creature.Health = value;
    }

    public DoubleAttackModifier(ICreature creature)
    {
        Creature = creature;
    }

    public void Attack(ICreature creature)
    {
        Creature.Attack(creature);
        if (creature.IsAlive() is ResultLifeOfCreature.CreatureStillAlive)
        {
            Creature.Attack(creature);
        }
    }

    public void TakeDamage(int damage)
    {
        Creature.TakeDamage(damage);
    }

    public ResultLifeOfCreature IsAlive()
    {
        return Creature.IsAlive();
    }

    public ICreature Clone()
    {
        ICreature cloneCreature = Creature.Clone();
        return cloneCreature;
    }
}