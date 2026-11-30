namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Train
{
    public decimal Speed { get; private set; }

    private decimal Weight { get; set; }

    private decimal Acceleration { get; set; }

    private decimal MaxForce { get; }

    private decimal Precision { get; }

    public Train(decimal mass, decimal maxForce, decimal precision = 1m)
    {
        if (mass <= 0) throw new ArgumentException("Mass must be positive");
        if (maxForce <= 0) throw new ArgumentException("MaxForce must be positive");
        if (precision <= 0) throw new ArgumentException("Precision must be positive");

        Weight = mass;
        MaxForce = maxForce;
        Precision = precision;
        Speed = 0;
        Acceleration = 0;
    }

    public bool ApplyForce(decimal force)
    {
        if (Math.Abs(force) > MaxForce)
            return false;

        Acceleration = force / Weight;
        return true;
    }

    public RouteResultBase Travel(decimal distance)
    {
        decimal time = 0;
        decimal remaining = distance;

        while (remaining > 0)
        {
            if (Speed <= 0 && Acceleration <= 0)
                return new FailureRouteResult();

            Speed += Acceleration * Precision;
            if (Speed < 0)
                return new FailureRouteResult();

            decimal covered = Speed * Precision;
            remaining -= covered;
            time += Precision;
        }

        return new SuccessRouteResult(time);
    }

    public bool IsSpeedOver(decimal limit)
    {
        return Speed > limit;
    }

    public void RestoreSpeed(decimal speed)
    {
        if (speed < 0) throw new ArgumentException("Speed cannot be negative");
        Speed = speed;
    }

    public void Stop()
    {
        Speed = 0;
        Acceleration = 0;
    }
}