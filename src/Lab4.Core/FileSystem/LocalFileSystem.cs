using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class LocalFileSystem : IFileSystem
{
    public bool DirectoryExists(FilePath path)
    {
        return Directory.Exists(path.Value);
    }

    public bool FileExists(FilePath path)
    {
        return File.Exists(path.Value);
    }

    public IEnumerable<FilePath> GetDirectories(FilePath path)
    {
        return Directory.GetDirectories(path.Value).Select(directoryPath => new FilePath(directoryPath));
    }

    public IEnumerable<FilePath> GetFiles(FilePath path)
    {
        return Directory.GetFiles(path.Value).Select(directoryPath => new FilePath(directoryPath));
    }

    public string ReadFileContent(FilePath path)
    {
        return File.ReadAllText(path.Value);
    }

    public void MoveFile(FilePath sourcePath, FilePath destinationPath)
    {
        File.Move(sourcePath.Value, destinationPath.Value);
    }

    public void CopyFile(FilePath sourcePath, FilePath destinationPath)
    {
        File.Copy(sourcePath.Value, destinationPath.Value);
    }

    public void DeleteFile(FilePath path)
    {
        File.Delete(path.Value);
    }

    public void RenameFile(FilePath path, string newName)
    {
        string? directory = Path.GetDirectoryName(path.Value);

        if (directory is null)
        {
            throw new DirectoryNotFoundException();
        }

        string newPath = Path.Combine(directory, newName);

        File.Move(path.Value, newPath);
    }
}
