namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Components;

public class DirectoryComponent : IFileSystemComponent
{
    private readonly List<IFileSystemComponent> _children = new();

    public string Name { get; }

    public DirectoryComponent(string name)
    {
        Name = name;
    }

    public void AddChild(IFileSystemComponent child)
    {
        _children.Add(child);
    }

    public IReadOnlyList<IFileSystemComponent> Children => _children;

    public void Accept(IFileSystemVisitor visitor, int depth)
    {
        visitor.VisitDirectory(this, depth);
    }
}
