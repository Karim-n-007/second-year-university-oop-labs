using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirror : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        (creature.Damage, creature.Health) = (creature.Health, creature.Damage);

        return creature;
    }
}
