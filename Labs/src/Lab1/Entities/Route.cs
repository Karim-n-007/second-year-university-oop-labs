using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Route
{
    private readonly Speed _speed;

    public Time Time { get; private set; }

    private readonly IReadOnlyList<IRoutePart> _parts;

    public Route(IReadOnlyList<IRoutePart> readOnlyList, Speed speed)
    {
        _parts = readOnlyList;
        _speed = speed;
        Time = new Time(0);
    }

    public SimulationResult Simulation(IMovable movable)
    {
        foreach (IRoutePart part in _parts)
        {
            SimulationResult result = part.SimulatePart(movable);

            if (result is SimulationResult.Success time)
            {
                Time += time.Value;
            }
            else
            {
                return result;
            }
        }

        if (movable.Speed > _speed)
        {
            return new SimulationResult.RouteSpeeding();
        }

        return new SimulationResult.Success(Time);
    }
}