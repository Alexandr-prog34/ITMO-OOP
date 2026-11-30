namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;

public class DefaultModeFactory : IModeFactory
{
    public IMode CreateMode(string modeName)
    {
        return modeName switch
        {
            "local" or "" or null => new LocalMode(),
            _ => throw new ArgumentException($"Unknown mode: {modeName}", nameof(modeName)),
        };
    }
}