namespace Itmo.ObjectOrientedProgramming.Lab3;

public interface IPrototype<out T> where T : IPrototype<T>
{
    T Clone();
}