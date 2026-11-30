using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.SymbolFormatter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class TreeListCommandParserLink : CommandParserLinkBase
{
    private readonly ITreeFormatter _formatter;
    private readonly Depth _defaultDepth;

    public TreeListCommandParserLink(ITreeFormatter formatter, Depth defaultDepth)
    {
        _formatter = formatter;
        _defaultDepth = defaultDepth;
    }

    public override ICommand Parse(
        string input,
        FileSystemContext context,
        IOutputWriter writer)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length >= 2 &&
            string.Equals(parts[0], "tree", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(parts[1], "list", StringComparison.OrdinalIgnoreCase))
        {
            Depth depth = _defaultDepth;

            if (parts.Length == 4 &&
                string.Equals(parts[2], "-d", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(parts[3], out int depthValue))
            {
                depth = new Depth(depthValue);
            }

            return new TreeListCommand(context, depth, writer, _formatter);
        }

        return CallNext(input, context, writer);
    }
}