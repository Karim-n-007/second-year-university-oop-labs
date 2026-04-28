using Itmo.ObjectOrientedProgramming.Lab3.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab3.Core;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

public class TableBuilder
{
    private const int MaxEntityCount = 7;

    private readonly List<ICreature> _creatures = [];

    public TableBuilder WithCreature(ICreature creature)
    {
        if (_creatures.Count is MaxEntityCount)
            throw new ArgumentException($"{nameof(creature)} must have at least {MaxEntityCount} creatures.");

        _creatures.Add(creature);
        return this;
    }

    public Table Build()
    {
        return new Table(_creatures.ToArray());
    }
}