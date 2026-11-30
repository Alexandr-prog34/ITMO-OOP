namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Components;

public interface IFileSystemComponent
{
    string Name { get; }

    void Accept(IFileSystemVisitor visitor, int depth);
}
