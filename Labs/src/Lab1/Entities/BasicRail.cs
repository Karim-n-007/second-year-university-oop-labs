using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class BasicRail : IRoutePart
{
    private readonly Distance _distance;
    private readonly Precision _precision;

    public BasicRail(Distance distance, Precision precision)
    {
        _distance = distance;
        _precision = precision;
    }

    public SimulationResult SimulatePart(IMovable movable)
    {
        return movable.Simulate(_distance, _precision);
    }
}