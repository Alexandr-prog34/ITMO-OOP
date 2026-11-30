using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Lab1TestCases
{
    [Fact]
    public void ValidRoute_SuccessfulRun()
    {
        var train = new Train(mass: 1000, maxForce: 5000, precision: 0.1m);

        var route = new Route(
            new ITrackSection[]
            {
                    new PowerTrack(100, 2000),
                    new NormalTrack(200),
            },
            endMaxSpeed: 300);

        RouteResultBase result = route.Run(train);
        Assert.IsType<SuccessRouteResult>(result);
    }

    [Fact]
    public void InvalidRoute_FailDueToForce()
    {
        var train = new Train(mass: 1000, maxForce: 10000, precision: 0.1m);

        var route = new Route(
            new ITrackSection[]
            {
                    new PowerTrack(660, 10000),
                    new NormalTrack(200),
            },
            endMaxSpeed: 100);

        RouteResultBase result = route.Run(train);

        Assert.IsType<FailureRouteResult>(result);
    }

    [Fact]
    public void RouteWithStation_SuccessfulRun()
    {
        var train = new Train(mass: 1000, maxForce: 5000, precision: 0.1m);

        var route = new Route(
            new ITrackSection[]
            {
                new PowerTrack(length: 50, force: 5000),
                new Station(loadUnloadTime: 10, maxAllowedSpeed: 100),
                new NormalTrack(length: 40),
            },
            endMaxSpeed: 200);

        RouteResultBase result = route.Run(train);

        Assert.IsType<SuccessRouteResult>(result);
    }

    [Fact]
    public void RouteWithStation_FailDueToForce()
    {
        var train = new Train(mass: 1000, maxForce: 10000, precision: 0.1m);

        var route = new Route(
            new ITrackSection[]
            {
                new PowerTrack(length: 660, force: 10000),
                new Station(loadUnloadTime: 10, maxAllowedSpeed: 100),
                new NormalTrack(length: 40),
            },
            endMaxSpeed: 200);

        RouteResultBase result = route.Run(train);

        Assert.IsType<FailureRouteResult>(result);
    }

    [Fact]
    public void RouteWithStation_FailDueToSpeed()
    {
        var train = new Train(mass: 1000, maxForce: 10000, precision: 0.1m);

        var route = new Route(
            new ITrackSection[]
            {
                new PowerTrack(length: 660, force: 10000),
                new Station(loadUnloadTime: 10, maxAllowedSpeed: 200),
                new NormalTrack(length: 40),
            },
            endMaxSpeed: 100);

        RouteResultBase result = route.Run(train);

        Assert.IsType<FailureRouteResult>(result);
    }

    [Fact]
    public void ComplexRoute_SuccessfulRun()
    {
        var train = new Train(mass: 1000, maxForce: 5000, precision: 0.1m);

        var route = new Route(
            new ITrackSection[]
            {
                new PowerTrack(length: 100, force: 4000),
                new NormalTrack(length: 50),
                new PowerTrack(length: 30, force: -3000),
                new Station(loadUnloadTime: 10, maxAllowedSpeed: 300),
                new NormalTrack(length: 50),
                new PowerTrack(length: 80, force: 5000),
                new NormalTrack(length: 40),
                new PowerTrack(length: 30, force: -5000),
            },
            endMaxSpeed: 300);

        RouteResultBase result = route.Run(train);

        Assert.IsType<SuccessRouteResult>(result);
    }

    [Fact]
    public void SingleNormalTrack_FailDueToTime()
    {
        var train = new Train(mass: 1000, maxForce: 5000, precision: 0.1m);

        var route = new Route(
            new ITrackSection[]
            {
                new NormalTrack(200),
            },
            endMaxSpeed: 500);

        RouteResultBase result = route.Run(train);

        Assert.IsType<FailureRouteResult>(result);
    }

    [Fact]
    public void PowerTrackWithNegativeForce_Fail()
    {
        var train = new Train(mass: 1000, maxForce: 5000, precision: 0.1m);

        decimal x = 50;
        decimal y = 4000;

        var route = new Route(
            new ITrackSection[]
            {
                new PowerTrack(length: x, force: y),
                new PowerTrack(length: x, force: -2 * y),
            },
            endMaxSpeed: 100);

        RouteResultBase result = route.Run(train);

        Assert.IsType<FailureRouteResult>(result);
    }
}
