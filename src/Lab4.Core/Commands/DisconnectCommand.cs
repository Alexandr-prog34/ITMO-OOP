using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class DisconnectCommand : ICommand
{
    private readonly FileSystemContext _context;

    public DisconnectCommand(FileSystemContext context)
    {
        _context = context;
    }

    public void Execute()
    {
        _context.Disconnect();
    }
}
