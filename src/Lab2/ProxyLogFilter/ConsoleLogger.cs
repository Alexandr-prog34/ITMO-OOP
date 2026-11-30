namespace Itmo.ObjectOrientedProgramming.Lab2.ProxyLogFilter;

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }
}
