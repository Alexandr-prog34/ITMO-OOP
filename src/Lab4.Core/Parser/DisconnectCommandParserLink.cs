using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class DisconnectCommandParserLink : CommandParserLinkBase
{
    public override ICommand Parse(
        string input,
        FileSystemContext context,
        IOutputWriter writer)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 1 &&
            string.Equals(parts[0], "disconnect", StringComparison.OrdinalIgnoreCase))
        {
            return new DisconnectCommand(context);
        }

        return CallNext(input, context, writer);
    }
}