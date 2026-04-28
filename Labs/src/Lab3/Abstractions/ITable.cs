namespace Itmo.ObjectOrientedProgramming.Lab3.Abstractions;

public interface ITable
{
    ICreature? GetDefender();

    ICreature? GetAttacker();
}
