using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class StrengthPotion : ISpell
{
    private const int IncreaseDamage = 5;

    public ICreature Apply(ICreature creature)
    {
        creature.Damage += IncreaseDamage;

        return creature;
    }
}
