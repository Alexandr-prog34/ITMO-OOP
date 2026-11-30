namespace Itmo.ObjectOrientedProgramming.Lab1;

public class NormalTrack : ITrackSection
{
    private decimal Length { get; }

    public NormalTrack(decimal length)
    {
        if (length <= 0) throw new ArgumentException("Length must be positive");

        Length = length;
    }

    public RouteResultBase Pass(Train train)
    {
        return train.Travel(Length);
    }
}