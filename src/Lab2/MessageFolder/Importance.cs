namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

public abstract record Importance
{
    public abstract bool IsHigherOrEqual(Importance other);

    public sealed record Low : Importance
    {
        public override bool IsHigherOrEqual(Importance other)
        {
            return other is Low;
        }
    }

    public sealed record Medium : Importance
    {
        public override bool IsHigherOrEqual(Importance other)
        {
            return other is Low or Medium;
        }
    }

    public sealed record High : Importance
    {
        public override bool IsHigherOrEqual(Importance other)
        {
            return true;
        }
    }
}
