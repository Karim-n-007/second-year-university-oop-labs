using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class StaminaPotion : ISpell
{
    private const int IncreaseHealth = 5;

    public ICreature Apply(ICreature creature)
    {
        creature.Health += IncreaseHealth;

        return creature;
    }
}
