using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities;

public class DeathlessHorror : ICreature
{
    private bool _wasDefeated;

    public DeathlessHorror(int damage, int health)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damage);
        ArgumentOutOfRangeException.ThrowIfNegative(health);

        Damage = damage;
        Health = health;
        Life = new ResultLifeOfCreature.CreatureStillAlive();
        _wasDefeated = false;
    }

    public int Damage { get; set; }

    public int Health { get; set; }

    public ResultLifeOfCreature Life { get; private set; }

    public void Attack(ICreature creature)
    {
        if (Health > 0)
        {
            creature.TakeDamage(Damage);
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health <= 0 && _wasDefeated)
        {
            Life = new ResultLifeOfCreature.CreatureWasDefeated();
        }
        else if (Health <= 0 && !_wasDefeated)
        {
            Health = 1;
            _wasDefeated = true;
        }
    }

    public void ChangeHealth(int health)
    {
        Health = health;
    }

    public void ChangeDamage(int damage)
    {
        Damage = damage;
    }

    public ICreature Clone()
    {
        return new DeathlessHorror(Damage, Health);
    }

    public ResultLifeOfCreature IsAlive()
    {
        return Life;
    }
}