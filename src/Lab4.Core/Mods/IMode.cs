using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;

public interface IMode
{
    string Name { get; }

    IFileSystem CreateFileSystem(FilePath rootPath);
}