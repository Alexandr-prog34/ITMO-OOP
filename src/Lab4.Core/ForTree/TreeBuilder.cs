using Itmo.ObjectOrientedProgramming.Lab4.Core.Components;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ForTree;

public class TreeBuilder
{
    private readonly IFileSystem _fileSystem;
    private readonly Depth _depth;

    public TreeBuilder(IFileSystem fileSystem, Depth depth)
    {
        _fileSystem = fileSystem;
        _depth = depth;
    }

    public IFileSystemComponent? Build(FilePath path, int currentDepth = 0)
    {
        if (!_depth.IsWithinLimit(currentDepth))
            return null;

        string name = Path.GetFileName(path.Value);
        if (string.IsNullOrEmpty(name))
            name = path.Value;

        var directory = new DirectoryComponent(name);

        try
        {
            IEnumerable<FilePath> subDirectories = _fileSystem.GetDirectories(path);
            foreach (FilePath subDirectory in subDirectories)
            {
                IFileSystemComponent? child = Build(subDirectory, currentDepth + 1);
                if (child is not null)
                    directory.AddChild(child);
            }

            IEnumerable<FilePath> files = _fileSystem.GetFiles(path);
            foreach (FilePath file in files)
            {
                string fileName = Path.GetFileName(file.Value);
                directory.AddChild(new FileComponent(fileName));
            }
        }
        catch (UnauthorizedAccessException)
        {
            directory.AddChild(new FileComponent("❌ Нет доступа"));
        }
        catch (DirectoryNotFoundException)
        {
            directory.AddChild(new FileComponent("❌ Директория не найдена"));
        }

        return directory;
    }
}
