using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeGotoCommand : ICommand
{
    private readonly FileSystemContext _context;
    private readonly FilePath _path;

    public TreeGotoCommand(FileSystemContext context, FilePath path)
    {
        _context = context;
        _path = path;
    }

    public void Execute()
    {
        if (!_context.IsConnected || _context.FileSystem is null)
            throw new InvalidOperationException("Система не подключена к ФС.");

        if (_context.RootPath is null)
            throw new InvalidOperationException("RootPath не установлен.");

        FilePath physicalTarget = _context.GetPhysicalPath(_path);

        string root = _context.RootPath.Value.Value;
        string full = physicalTarget.Value;

        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Нельзя выйти за пределы корня подключения.");

        if (!_context.FileSystem.DirectoryExists(physicalTarget))
            throw new DirectoryNotFoundException($"Директория '{full}' не найдена.");

        string relative = full.Substring(root.Length)
            .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        var newLocalPath = new FilePath(relative);

        _context.SetLocalPath(newLocalPath);

        Console.WriteLine($"Current position LocalPath : {newLocalPath.Value}");
    }
}
