namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private readonly List<ITrackSection> _sections;

    private decimal EndMaxSpeed { get; }

    public Route(IEnumerable<ITrackSection> sections, decimal endMaxSpeed)
    {
        _sections = new List<ITrackSection>(sections);
        EndMaxSpeed = endMaxSpeed;
    }

    public RouteResultBase Run(Train train)
    {
        decimal totalTime = 0;

        foreach (ITrackSection section in _sections)
        {
            RouteResultBase result = section.Pass(train);
            if (result is FailureRouteResult)
                return new FailureRouteResult();

            totalTime += result.Time;
        }

        if (train.IsSpeedOver(EndMaxSpeed))
            return new FailureRouteResult();

        train.Stop();

        return new SuccessRouteResult(totalTime);
    }
}