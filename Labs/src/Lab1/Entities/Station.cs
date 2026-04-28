using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Station : IRoutePart
{
    private readonly Speed _speed;
    private readonly Time _passangersWaitingTime;

    public Station(Speed speedLimit, Time passengersWaitingTime)
    {
        _speed = speedLimit;
        _passangersWaitingTime = passengersWaitingTime;
    }

    public SimulationResult SimulatePart(IMovable movable)
    {
        if (movable.Speed > _speed)
        {
            return new SimulationResult.StationSpeeding();
        }

        return new SimulationResult.Success(_passangersWaitingTime);
    }
}