using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ConnectCommand : ICommand
{
    private readonly FileSystemContext _context;
    private readonly FilePath _rootPath;
    private readonly IMode _mode;

    public ConnectCommand(FileSystemContext context, FilePath rootPath, IMode mode)
    {
        _context = context;
        _rootPath = rootPath;
        _mode = mode;
    }

    public void Execute()
    {
        _context.Connect(_rootPath, _mode);
    }
}