namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

public class ConsoleOutputWriter : IOutputWriter
{
    public void WriteLine(string message)
    {
        Console.WriteLine(message);
    }
}
