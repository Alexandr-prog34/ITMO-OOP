namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;

public interface IModeFactory
{
    IMode CreateMode(string modeName);
}