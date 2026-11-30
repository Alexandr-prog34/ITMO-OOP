using Itmo.ObjectOrientedProgramming.Lab4.Core.Components;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ForTree;
using Itmo.ObjectOrientedProgramming.Lab4.Core.SymbolFormatter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeListCommand : ICommand
{
    private readonly FileSystemContext _context;
    private readonly Depth _depth;
    private readonly IOutputWriter _outputWriter;
    private readonly ITreeFormatter _formatter;

    public TreeListCommand(
        FileSystemContext context,
        Depth depth,
        IOutputWriter outputWriter,
        ITreeFormatter formatter)
    {
        _context = context;
        _depth = depth;
        _outputWriter = outputWriter;
        _formatter = formatter;
    }

    public void Execute()
    {
        if (!_context.IsConnected || _context.FileSystem is null)
            throw new InvalidOperationException("Система не подключена к ФС.");

        FilePath currentPath = _context.GetCurrentPhysicalPath();

        var builder = new TreeBuilder(_context.FileSystem, _depth);
        IFileSystemComponent? rootComponent = builder.Build(currentPath, 0);
        if (rootComponent is null) return;

        var visitor = new RenderTreeVisitor(_outputWriter, _formatter, _depth);
        rootComponent.Accept(visitor, depth: 0);
    }
}
