using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Context;

public class FileSystemContext
{
    public FilePath? RootPath { get; private set; }

    public FilePath? LocalPath { get; private set; }

    public IFileSystem? FileSystem { get; private set; }

    public IMode? Mode { get; private set; }

    public bool IsConnected => RootPath is not null;

    public void Connect(FilePath absoluteRootPath, IMode mode)
    {
        if (!absoluteRootPath.IsRooted)
            throw new ArgumentException("Путь подключения должен быть абсолютным!", nameof(absoluteRootPath));

        ArgumentNullException.ThrowIfNull(mode);

        RootPath = absoluteRootPath;
        LocalPath = null;

        Mode = mode;
        FileSystem = mode.CreateFileSystem(absoluteRootPath);
    }

    public void Disconnect()
    {
        RootPath = null;
        LocalPath = null;
        FileSystem = null;
        Mode = null;
    }

    public void SetLocalPath(FilePath newLocalPath)
    {
        if (newLocalPath.IsRooted)
            throw new InvalidOperationException("Локальный путь не может быть абсолютным!");
        LocalPath = newLocalPath;
    }

    public FilePath GetPhysicalPath(FilePath anyPath)
    {
        if (!IsConnected)
            throw new InvalidOperationException("Система не подключена к ФС");

        FilePath target;
        if (anyPath.IsRooted)
        {
            target = anyPath.TrimStartSeparators();
        }
        else
        {
            target = LocalPath is not null
                ? LocalPath.Value.Combine(anyPath)
                : anyPath;
        }

        FilePath fullPath = RootPath is not null
            ? RootPath.Value.Combine(target)
            : target;

        return fullPath.Normalize();
    }

    public FilePath GetCurrentPhysicalPath()
    {
        if (!IsConnected)
            throw new InvalidOperationException("Система не подключена к ФС");

        if (RootPath is null)
            throw new InvalidOperationException("RootPath не установлен");

        if (LocalPath is null || string.IsNullOrEmpty(LocalPath.Value.Value))
            return RootPath.Value;

        return RootPath.Value.Combine(LocalPath.Value);
    }
}
