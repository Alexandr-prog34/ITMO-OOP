namespace Itmo.ObjectOrientedProgramming.Lab1;

public class PowerTrack : ITrackSection
{
    private decimal Length { get; }

    private decimal Force { get; }

    public PowerTrack(decimal length, decimal force)
    {
        if (length <= 0) throw new ArgumentException("Length must be positive");

        Length = length;
        Force = force;
    }

    public RouteResultBase Pass(Train train)
    {
        if (!train.ApplyForce(Force))
            return new FailureRouteResult();

        return train.Travel(Length);
    }
}