using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class AmuletOfProtection : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        return new MagicShieldModifier(creature);
    }
}
