using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Core;

public class CreatureCatalog
{
    private readonly List<ICreature> _creatures = [];

    public IReadOnlyCollection<ICreature> GetCatalog()
    {
        return _creatures.AsReadOnly();
    }

    public void AddCreature(ICreature creature)
    {
        _creatures.Add(creature);
    }

    public void AddDoubleAttack()
    {
        int lastIndex = _creatures.Count - 1;
        if (lastIndex >= 0)
        {
            _creatures[lastIndex] = new DoubleAttackModifier(_creatures[lastIndex]);
        }
    }

    public void AddMagicShield()
    {
        int lastIndex = _creatures.Count - 1;
        if (lastIndex >= 0)
        {
            _creatures[lastIndex] = new MagicShieldModifier(_creatures[lastIndex]);
        }
    }

    public void ChangeHealth(int health)
    {
        int lastIndex = _creatures.Count - 1;
        if (lastIndex >= 0)
        {
            _creatures[lastIndex].Health = health;
        }
    }

    public void ChangeDamage(int damage)
    {
        int lastIndex = _creatures.Count - 1;
        if (lastIndex >= 0)
        {
            _creatures[lastIndex].Health = damage;
        }
    }
}
