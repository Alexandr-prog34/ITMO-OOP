namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class CommandInvoker
{
    public void Invoke(ICommand command)
    {
        command.Execute();
    }
}
