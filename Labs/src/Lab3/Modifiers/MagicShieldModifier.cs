using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class MagicShieldModifier : ICreature
{
    public ICreature Creature { get; }

    private bool _shieldWasUsed;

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

    public MagicShieldModifier(ICreature creature)
    {
        Creature = creature;
        _shieldWasUsed = false;
    }

    public void Attack(ICreature creature)
    {
        Creature.Attack(creature);
    }

    public void TakeDamage(int damage)
    {
        if (_shieldWasUsed)
        {
            Creature.TakeDamage(damage);
        }
        else
        {
            _shieldWasUsed = true;
        }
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