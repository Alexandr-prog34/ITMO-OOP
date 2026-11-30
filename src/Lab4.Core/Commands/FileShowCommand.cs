using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileShowCommand : ICommand
{
    private readonly FileSystemContext _context;
    private readonly FilePath _path;
    private readonly IOutputWriter _outputWriter;

    public FileShowCommand(
        FileSystemContext context,
        FilePath path,
        IOutputWriter outputWriter)
    {
        _context = context;
        _path = path;
        _outputWriter = outputWriter;
    }

    public void Execute()
    {
        if (!_context.IsConnected || _context.FileSystem is null)
            throw new InvalidOperationException("Система не подключена к ФС.");

        FilePath physicalPath = _context.GetPhysicalPath(_path);

        if (!_context.FileSystem.FileExists(physicalPath))
            throw new FileNotFoundException($"Файл не найден: {physicalPath.Value}");

        string content = _context.FileSystem.ReadFileContent(physicalPath);

        _outputWriter.WriteLine($"===== {_path.Value} =====");
        _outputWriter.WriteLine(content);
        _outputWriter.WriteLine("===== END =====");
    }
}