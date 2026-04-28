using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core;

public class Table : ITable
{
    private readonly IReadOnlyCollection<ICreature> _creatures;

    public Table(IReadOnlyCollection<ICreature> creatures)
    {
        _creatures = creatures;
    }

    public ICreature? GetAttacker()
    {
        foreach (ICreature creature in _creatures)
        {
            if (creature.IsAlive() is ResultLifeOfCreature.CreatureStillAlive)
            {
                return creature;
            }
        }

        return null;
    }

    public ICreature? GetDefender()
    {
        foreach (ICreature creature in _creatures.Reverse())
        {
            if (creature.IsAlive() is ResultLifeOfCreature.CreatureStillAlive)
            {
                return creature;
            }
        }

        return null;
    }
}