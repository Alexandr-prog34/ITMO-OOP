using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class FileShowCommandParserLink : CommandParserLinkBase
{
    public override ICommand Parse(
        string input,
        FileSystemContext context,
        IOutputWriter writer)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length >= 3 &&
            string.Equals(parts[0], "file", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(parts[1], "show", StringComparison.OrdinalIgnoreCase))
        {
            var path = new FilePath(parts[2]);

            return new FileShowCommand(context, path, writer);
        }

        return CallNext(input, context, writer);
    }
}