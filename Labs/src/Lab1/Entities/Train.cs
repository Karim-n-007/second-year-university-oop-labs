using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Train : IMovable
{
    private readonly Weight _weight;

    private readonly Force _maxForce;

    public Acceleration Acceleration { get; private set; }

    public Speed Speed { get; private set; }

    public Time Time { get; private set; }

    public Train(Weight weight, Force maxForce, Acceleration acceleration, Speed speed, Time time)
    {
        _weight = weight;
        _maxForce = maxForce;
        Acceleration = acceleration;
        Speed = speed;
        Time = time;
    }

    public SimulationResult ApplyForce(Force force)
    {
        if (force > _maxForce || force < (new Force(0) - _maxForce))
        {
            return new SimulationResult.ForceGreaterThanMaximum();
        }

        Acceleration = force.CalculateAcceleration(_weight);

        return new SimulationResult.Success(new Time(0));
    }

    public SimulationResult Simulate(Distance distance, Precision precision)
    {
        var currentDistance = new Distance(0);
        var currentTime = new Time(0);

        while (currentDistance < distance)
        {
            Speed = Speed.CalculateSpeed(Acceleration, precision);
            var oneMovement = new Distance(Speed.Value * precision.Value);

            if (oneMovement <= new Distance(0))
            {
                return new SimulationResult.TrainStopped();
            }

            currentTime += precision;
            currentDistance += oneMovement;
        }

        Time += currentTime;

        return new SimulationResult.Success(Time);
    }
}
