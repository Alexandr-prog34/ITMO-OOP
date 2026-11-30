using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileRenameCommand : ICommand
{
    private readonly FileSystemContext _context;
    private readonly FilePath _path;
    private readonly string _newName;
    private readonly IOutputWriter _outputWriter;

    public FileRenameCommand(
        FileSystemContext context,
        FilePath path,
        string newName,
        IOutputWriter outputWriter)
    {
        _context = context;
        _path = path;
        _newName = newName;
        _outputWriter = outputWriter;
    }

    public void Execute()
    {
        if (!_context.IsConnected || _context.FileSystem is null)
            throw new InvalidOperationException("Система не подключена к ФС.");

        FilePath physicalPath = _context.GetPhysicalPath(_path);

        if (!_context.FileSystem.FileExists(physicalPath))
            throw new FileNotFoundException($"Файл не найден: {physicalPath.Value}");

        if (_newName.Contains(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal) ||
            _newName.Contains(Path.AltDirectorySeparatorChar.ToString(), StringComparison.Ordinal))
        {
            throw new ArgumentException(
                "Новое имя не должно содержать символы пути (/, \\).",
                nameof(_newName));
        }

        string? directory = Path.GetDirectoryName(physicalPath.Value);
        if (string.IsNullOrEmpty(directory))
            throw new InvalidOperationException("Не удалось определить директорию файла.");

        var newPhysicalPath = new FilePath(Path.Combine(directory, _newName));

        if (_context.FileSystem.FileExists(newPhysicalPath))
            throw new IOException($"Файл с именем '{_newName}' уже существует в этой директории.");

        _context.FileSystem.MoveFile(physicalPath, newPhysicalPath);

        _outputWriter.WriteLine(
            $"Файл переименован: {Path.GetFileName(physicalPath.Value)} -> {_newName}");
    }
}