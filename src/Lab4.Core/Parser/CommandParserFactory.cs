using Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.SymbolFormatter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class CommandParserFactory : ICommandParserFactory
{
    private readonly IModeFactory _modeFactory;
    private readonly ITreeFormatter _treeFormatter;
    private readonly Depth _defaultDepth;

    public CommandParserFactory(IModeFactory modeFactory, ITreeFormatter treeFormatter, Depth defaultDepth)
    {
        _modeFactory = modeFactory;
        _treeFormatter = treeFormatter;
        _defaultDepth = defaultDepth;
    }

    public ICommandParserService Create()
    {
        return new ConnectCommandParserLink(_modeFactory)
        .AddNext(new DisconnectCommandParserLink())
        .AddNext(new TreeListCommandParserLink(_treeFormatter, _defaultDepth))
        .AddNext(new TreeGotoCommandParserLink())
        .AddNext(new FileShowCommandParserLink())
        .AddNext(new FileMoveCommandParserLink())
        .AddNext(new FileCopyCommandParserLink())
        .AddNext(new FileDeleteCommandParserLink())
        .AddNext(new FileRenameCommandParserLink());
    }
}