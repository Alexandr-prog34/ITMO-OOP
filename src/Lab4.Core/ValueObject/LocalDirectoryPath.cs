using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

public readonly struct LocalDirectoryPath
{
    public FilePath RelativePath { get; }

    public LocalDirectoryPath(FilePath relativePath)
    {
        RelativePath = relativePath;
    }

    public void EnsureExistsInsideRoot(FileSystemContext context)
    {
        if (!context.IsConnected || context.FileSystem is null || context.RootPath is null)
            throw new InvalidOperationException("Система не подключена к ФС.");

        FilePath physical = context.GetPhysicalPath(RelativePath);

        if (!context.FileSystem.DirectoryExists(physical))
        {
            throw new DirectoryNotFoundException(
                $"Директория '{physical.Value}' не найдена.");
        }
    }
}
