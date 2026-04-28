using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public abstract record GetSimulationResult
{
    public sealed record Success(Time Value) : GetSimulationResult;

    public sealed record RouteSpeeding : GetSimulationResult;

    public sealed record StationSpeeding : GetSimulationResult;

    public sealed record TrainStopped : GetSimulationResult;

    public sealed record ForceGreaterThanMaximum : GetSimulationResult;
}