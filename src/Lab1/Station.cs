namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Station : ITrackSection
{
    private decimal LoadUnloadTime { get; }

    private decimal MaxAllowedSpeed { get; }

    public Station(decimal loadUnloadTime, decimal maxAllowedSpeed)
    {
        if (loadUnloadTime < 0) throw new ArgumentException("LoadUnloadTime cannot be negative");
        if (maxAllowedSpeed < 0) throw new ArgumentException("MaxAllowedSpeed cannot be negative");

        LoadUnloadTime = loadUnloadTime;
        MaxAllowedSpeed = maxAllowedSpeed;
    }

    public RouteResultBase Pass(Train train)
    {
        if (train.Speed > MaxAllowedSpeed)
            return new FailureRouteResult();

        decimal arrivalSpeed = train.Speed;

        train.Stop();

        decimal time = LoadUnloadTime;

        train.RestoreSpeed(arrivalSpeed);

        return new SuccessRouteResult(time);
    }
}