namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

public readonly record struct Depth
{
    public int Value { get; }

    public Depth(int value)
    {
        if (value < 0)
            throw new ArgumentException("Глубина не может быть отрицательной.", nameof(value));

        Value = value;
    }

    public bool IsWithinLimit(int currentDepth)
    {
        return currentDepth <= Value;
    }

    public static Depth Unlimited => new Depth(int.MaxValue);

    public static Depth Default()
    {
        return new Depth(1);
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}
