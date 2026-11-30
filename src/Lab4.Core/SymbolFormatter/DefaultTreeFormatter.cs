namespace Itmo.ObjectOrientedProgramming.Lab4.Core.SymbolFormatter;

public class DefaultTreeFormatter : ITreeFormatter
{
    public string DirectorySymbol => "📁";

    public string FileSymbol => "📄";

    public string Indent(int depth) => new string(' ', depth * 2);
}