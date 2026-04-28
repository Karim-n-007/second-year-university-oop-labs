using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities;

public class EvilFighter : ICreature
{
    public EvilFighter(int damage, int health)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damage);
        ArgumentOutOfRangeException.ThrowIfNegative(health);

        Damage = damage;
        Health = health;
        Life = new ResultLifeOfCreature.CreatureStillAlive();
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

        if (Health <= 0)
        {
            Life = new ResultLifeOfCreature.CreatureWasDefeated();
        }
        else
        {
            Damage *= 2;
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
        return new EvilFighter(Damage, Health);
    }

    public ResultLifeOfCreature IsAlive()
    {
        return Life;
    }
}