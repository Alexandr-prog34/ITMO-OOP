namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Components;

public class FileComponent : IFileSystemComponent
{
    public string Name { get; }

    public FileComponent(string name)
    {
        Name = name;
    }

    public void Accept(IFileSystemVisitor visitor, int depth)
    {
        visitor.VisitFile(this, depth);
    }
}
