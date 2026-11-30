using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;

public class LocalMode : IMode
{
    public string Name => "local";

    public IFileSystem CreateFileSystem(FilePath rootPath)
    {
        return new LocalFileSystem();
    }
}
