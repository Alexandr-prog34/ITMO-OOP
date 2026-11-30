using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IFileSystem
{
    bool DirectoryExists(FilePath path);

    bool FileExists(FilePath path);

    IEnumerable<FilePath> GetDirectories(FilePath path);

    IEnumerable<FilePath> GetFiles(FilePath path);

    string ReadFileContent(FilePath path);

    void MoveFile(FilePath sourcePath, FilePath destinationPath);

    void CopyFile(FilePath sourcePath, FilePath destinationPath);

    void DeleteFile(FilePath path);

    void RenameFile(FilePath path, string newName);
}
