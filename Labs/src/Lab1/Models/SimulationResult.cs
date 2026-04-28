using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public abstract record SimulationResult
{
    public sealed record Success(Time Value) : SimulationResult;

    public sealed record RouteSpeeding : SimulationResult;

    public sealed record StationSpeeding : SimulationResult;

    public sealed record TrainStopped : SimulationResult;

    public sealed record ForceGreaterThanMaximum : SimulationResult;
}