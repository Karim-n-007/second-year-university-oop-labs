using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TrainTests
{
    [Fact]
    public void ShouldSuccessRouteAfterForceRailsAndDefaultRails()
    {
        var weightTrain = new Weight(1000);
        var maxForceTrain = new Force(10000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var forceRail = new Force(100);
        var distanceRail = new Distance(1000);
        var precisionRail = new Precision(1);

        IRoutePart forceRoutePart = new ForceRail(forceRail, distanceRail, precisionRail);
        IRoutePart basicRoutePart = new BasicRail(distanceRail, precisionRail);

        var list = new List<IRoutePart>
        {
            forceRoutePart,
            basicRoutePart,
        };

        var maxSpeedRoute = new Speed(50);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.Success>(result);
    }

    [Fact]
    public void ShouldFailRouteAfterForceRailsAndDefaultRailsWithSpeeding()
    {
        var weightTrain = new Weight(1000);
        var maxForceTrain = new Force(10000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var forceRail = new Force(1000);
        var distanceRail = new Distance(1000);
        var precisionRail = new Precision(1);

        IRoutePart forceRoutePart = new ForceRail(forceRail, distanceRail, precisionRail);
        IRoutePart basicRoutePart = new BasicRail(distanceRail, precisionRail);

        var list = new List<IRoutePart>
        {
            forceRoutePart,
            basicRoutePart,
        };

        var maxSpeedRoute = new Speed(50);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.RouteSpeeding>(result);
    }

    [Fact]
    public void ShouldSuccessRouteWithStationWithoutSpeeding()
    {
        var weightTrain = new Weight(1000);
        var maxForceTrain = new Force(10000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var forceRail = new Force(100);
        var distanceRail = new Distance(1000);
        var precisionRail = new Precision(1);
        var maxSpeedStation = new Speed(50);
        var passengersWaitingTime = new Time(300);

        IRoutePart forceRoutePart = new ForceRail(forceRail, distanceRail, precisionRail);
        IRoutePart basicRoutePart = new BasicRail(distanceRail, precisionRail);
        IRoutePart station = new Station(maxSpeedStation, passengersWaitingTime);
        IRoutePart basicRoutePart2 = new BasicRail(distanceRail, precisionRail);

        var list = new List<IRoutePart>
        {
            forceRoutePart,
            basicRoutePart,
            station,
            basicRoutePart2,
        };

        var maxSpeedRoute = new Speed(50);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.Success>(result);
    }

    [Fact]
    public void ShouldFailOnStationWithSpeeding()
    {
        var weightTrain = new Weight(1000);
        var maxForceTrain = new Force(10000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var forceRail = new Force(10000);
        var distanceRail = new Distance(1000);
        var precisionRail = new Precision(1);
        var maxSpeedStation = new Speed(50);
        var passengersWaitingTime = new Time(300);

        IRoutePart forceRoutePart = new ForceRail(forceRail, distanceRail, precisionRail);
        IRoutePart station = new Station(maxSpeedStation, passengersWaitingTime);
        IRoutePart basicRoutePart = new BasicRail(distanceRail, precisionRail);

        var list = new List<IRoutePart>
        {
            forceRoutePart,
            station,
            basicRoutePart,
        };

        var maxSpeedRoute = new Speed(100);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.StationSpeeding>(result);
    }

    [Fact]
    public void ShouldFailOnRouteWithSpeeding()
    {
        var weightTrain = new Weight(1000);
        var maxForceTrain = new Force(10000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var forceRail = new Force(1000);
        var distanceRail = new Distance(1000);
        var precisionRail = new Precision(1);
        var maxSpeedStation = new Speed(100);
        var passengersWaitingTime = new Time(300);

        IRoutePart forceRoutePart = new ForceRail(forceRail, distanceRail, precisionRail);
        IRoutePart basicRoutePart = new BasicRail(distanceRail, precisionRail);
        IRoutePart station = new Station(maxSpeedStation, passengersWaitingTime);
        IRoutePart basicRoutePart2 = new BasicRail(distanceRail, precisionRail);

        var list = new List<IRoutePart>
        {
            forceRoutePart,
            basicRoutePart,
            station,
            basicRoutePart2,
        };

        var maxSpeedRoute = new Speed(50);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.RouteSpeeding>(result);
    }

    [Fact]
    public void ShouldSuccessAfterSeveralForceRailsAndDefaultRails()
    {
        var weightTrain = new Weight(1000);
        var maxForceTrain = new Force(10000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var forceRail = new Force(1000);
        var distanceRail = new Distance(1000);
        var precisionRail = new Precision(1);
        var maxSpeedStation = new Speed(50);
        var passengersWaitingTime = new Time(300);
        var slowDownForceRail = new Force(-950);

        IRoutePart forceRoutePart = new ForceRail(forceRail, distanceRail, precisionRail);
        IRoutePart basicRoutePart = new BasicRail(distanceRail, precisionRail);
        IRoutePart forceRoutePart2 = new ForceRail(slowDownForceRail, distanceRail, precisionRail);
        IRoutePart station = new Station(maxSpeedStation, passengersWaitingTime);
        IRoutePart basicRoutePart2 = new BasicRail(distanceRail, precisionRail);
        IRoutePart forceRoutePart3 = new ForceRail(forceRail, distanceRail, precisionRail);
        IRoutePart basicRoutePart3 = new BasicRail(distanceRail, precisionRail);
        IRoutePart forceRoutePart4 = new ForceRail(slowDownForceRail, distanceRail, precisionRail);

        var list = new List<IRoutePart>
        {
            forceRoutePart,
            basicRoutePart,
            forceRoutePart2,
            station,
            basicRoutePart2,
            forceRoutePart3,
            basicRoutePart3,
            forceRoutePart4,
        };

        var maxSpeedRoute = new Speed(50);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.Success>(result);
    }

    [Fact]
    public void ShouldFailJustDefaultRail()
    {
        var weightTrain = new Weight(1000);
        var maxForceTrain = new Force(10000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var distanceRail = new Distance(1000);
        var precisionRail = new Precision(1);

        IRoutePart basicRoutePart = new BasicRail(distanceRail, precisionRail);

        var list = new List<IRoutePart>
        {
            basicRoutePart,
        };

        var maxSpeedRoute = new Speed(50);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.TrainStopped>(result);
    }

    [Fact]
    public void ShouldFailWithRandomData()
    {
        var weightTrain = new Weight(1000);
        var maxForceTrain = new Force(10000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var precisionRail = new Precision(1);
        var x = new Distance(100);
        var y = new Force(200);
        var y2 = new Force(-200);

        IRoutePart forceRoutePart = new ForceRail(y, x, precisionRail);
        IRoutePart forceRoutePart2 = new ForceRail(y2, x, precisionRail);

        var list = new List<IRoutePart>
        {
            forceRoutePart,
            forceRoutePart2,
        };

        var maxSpeedRoute = new Speed(50);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.TrainStopped>(result);
    }

    [Fact]
    public void ShouldFailBecauseApplyForceGreaterThanForceOfTheTrain()
    {
        var weightTrain = new Weight(1000);
        var acceleration = new Acceleration(0);
        var speed = new Speed(0);
        var time = new Time(0);
        var maxForceTrain = new Force(100);

        var train = new Train(weightTrain, maxForceTrain, acceleration, speed, time);

        var forceRail = new Force(200);
        var distanceRail = new Distance(1000);
        var precisionRail = new Precision(1);

        IRoutePart forceRoutePart = new ForceRail(forceRail, distanceRail, precisionRail);
        IRoutePart basicRoutePart = new BasicRail(distanceRail, precisionRail);

        var list = new List<IRoutePart>
        {
            forceRoutePart,
            basicRoutePart,
        };

        var maxSpeedRoute = new Speed(50);
        var route = new Route(list, maxSpeedRoute);

        SimulationResult result = route.Simulation(train);

        Assert.IsType<SimulationResult.ForceGreaterThanMaximum>(result);
    }
}