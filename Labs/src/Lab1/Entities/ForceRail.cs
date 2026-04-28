using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class ForceRail : IRoutePart
{
    private readonly Force _force;
    private readonly Distance _distance;
    private readonly Precision _precision;

    public ForceRail(Force force, Distance distance, Precision precision)
    {
        _force = force;
        _distance = distance;
        _precision = precision;
    }

    public SimulationResult SimulatePart(IMovable movable)
    {
        SimulationResult result = movable.ApplyForce(_force);
        if (result is not SimulationResult.Success)
        {
            return result;
        }

        result = movable.Simulate(_distance, _precision);
        return result;
    }
}