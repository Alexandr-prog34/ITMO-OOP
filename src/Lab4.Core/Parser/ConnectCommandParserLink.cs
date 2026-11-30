using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class ConnectCommandParserLink : CommandParserLinkBase
{
    private readonly IModeFactory _modeFactory;

    public ConnectCommandParserLink(IModeFactory modeFactory)
    {
        _modeFactory = modeFactory;
    }

    public override ICommand Parse(
        string input,
        FileSystemContext context,
        IOutputWriter writer)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 3 &&
            string.Equals(parts[0], "connect", StringComparison.OrdinalIgnoreCase))
        {
            var path = new FilePath(parts[1]);
            IMode mode = _modeFactory.CreateMode(parts[2]);
            return new ConnectCommand(context, path, mode);
        }

        return CallNext(input, context, writer);
    }
}
