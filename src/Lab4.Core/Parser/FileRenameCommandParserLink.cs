using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class FileRenameCommandParserLink : CommandParserLinkBase
{
    public override ICommand Parse(
        string input,
        FileSystemContext context,
        IOutputWriter writer)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 4 &&
            string.Equals(parts[0], "file", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(parts[1], "rename", StringComparison.OrdinalIgnoreCase))
        {
            var path = new FilePath(parts[2]);
            string newName = parts[3];

            return new FileRenameCommand(context, path, newName, writer);
        }

        return CallNext(input, context, writer);
    }
}