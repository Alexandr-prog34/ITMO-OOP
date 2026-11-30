namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Components;

public interface IFileSystemVisitor
{
    void VisitDirectory(DirectoryComponent directory, int depth);

    void VisitFile(FileComponent file, int depth);
}
