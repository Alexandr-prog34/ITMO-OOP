using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileMoveCommand : ICommand
{
    private readonly FileSystemContext _context;
    private readonly FilePath _sourcePath;
    private readonly FilePath _destinationPath;
    private readonly IOutputWriter _outputWriter;

    public FileMoveCommand(
        FileSystemContext context,
        FilePath sourcePath,
        FilePath destinationPath,
        IOutputWriter outputWriter)
    {
        _context = context;
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
        _outputWriter = outputWriter;
    }

    public void Execute()
    {
        if (!_context.IsConnected || _context.FileSystem is null)
            throw new InvalidOperationException("Система не подключена к ФС.");

        FilePath physicalSource = _context.GetPhysicalPath(_sourcePath);

        if (!_context.FileSystem.FileExists(physicalSource))
            throw new FileNotFoundException($"Файл-источник не найден: {physicalSource.Value}");

        var localDestinationDir = new LocalDirectoryPath(_destinationPath);
        localDestinationDir.EnsureExistsInsideRoot(_context);

        FilePath physicalDestinationDir = _context.GetPhysicalPath(_destinationPath);

        string fileName = Path.GetFileName(physicalSource.Value);
        FilePath physicalDestinationFile =
            physicalDestinationDir.Combine(new FilePath(fileName));

        if (_context.FileSystem.FileExists(physicalDestinationFile))
        {
            throw new IOException(
        $"Файл назначения уже существует: {physicalDestinationFile.Value}");
        }

        _context.FileSystem.MoveFile(physicalSource, physicalDestinationFile);

        _outputWriter.WriteLine(
            $"Файл перемещён: {physicalSource.Value} -> {physicalDestinationFile.Value}");
    }
}