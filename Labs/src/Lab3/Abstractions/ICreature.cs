using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Abstractions;

public interface ICreature : ICreaturePrototype
{
    int Damage { get; set; }

    int Health { get; set; }

    void Attack(ICreature creature);

    void TakeDamage(int damage);

    ResultLifeOfCreature IsAlive();
}
