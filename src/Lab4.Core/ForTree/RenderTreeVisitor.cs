using Itmo.ObjectOrientedProgramming.Lab4.Core.Components;
using Itmo.ObjectOrientedProgramming.Lab4.Core.SymbolFormatter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ForTree;

public class RenderTreeVisitor : IFileSystemVisitor
{
    private readonly IOutputWriter _writer;
    private readonly ITreeFormatter _formatter;

    private readonly Depth _depth;

    public RenderTreeVisitor(IOutputWriter writer, ITreeFormatter formatter, Depth depth)
    {
        _writer = writer;
        _formatter = formatter;
        _depth = depth;
    }

    public void VisitDirectory(DirectoryComponent directory, int depth)
    {
        string indent = _formatter.Indent(depth);
        _writer.WriteLine($"{indent}{_formatter.DirectorySymbol} {directory.Name}/");

        if (depth >= _depth.Value)
            return;

        foreach (IFileSystemComponent child in directory.Children)
            child.Accept(this, depth + 1);
    }

    public void VisitFile(FileComponent file, int depth)
    {
        string indent = _formatter.Indent(depth);
        _writer.WriteLine($"{indent}{_formatter.FileSymbol} {file.Name}");
    }
}