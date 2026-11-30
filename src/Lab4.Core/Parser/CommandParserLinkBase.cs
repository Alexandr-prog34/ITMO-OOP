using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public abstract class CommandParserLinkBase : ICommandParserLink
{
    private ICommandParserLink? _next;

    public abstract ICommand Parse(
        string input,
        FileSystemContext context,
        IOutputWriter writer);

    public ICommandParserLink AddNext(ICommandParserLink nextCommand)
    {
        if (_next is null)
            _next = nextCommand;
        else
            _next.AddNext(nextCommand);

        return this;
    }

    protected ICommand CallNext(
        string input,
        FileSystemContext context,
        IOutputWriter writer)
    {
        if (_next is null)
            throw new InvalidOperationException("Не найден обработчик для команды.");

        return _next.Parse(input, context, writer);
    }
}
