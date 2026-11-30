namespace Itmo.ObjectOrientedProgramming.Lab4.Core.SymbolFormatter;

public interface ITreeFormatter
{
    string DirectorySymbol { get; }

    string FileSymbol { get; }

    string Indent(int depth);
}