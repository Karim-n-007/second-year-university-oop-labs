using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public interface IMovable
{
    SimulationResult ApplyForce(Force force);

    SimulationResult Simulate(Distance distance, Precision precision);

    Speed Speed { get; }
}