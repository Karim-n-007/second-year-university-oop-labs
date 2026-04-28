using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public interface IRoutePart
{
    SimulationResult SimulatePart(IMovable movable);
}