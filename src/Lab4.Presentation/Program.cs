using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ForTree;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.SymbolFormatter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class Program
{
    public static void Main()
    {
        var filesystem = new FileSystemContext();
        var formatter = new DefaultTreeFormatter();
        var writter = new ConsoleOutputWriter();
        var depth = new Depth(1);

        var treerender = new RenderTreeVisitor(writter, formatter, depth);
        var mode = new DefaultModeFactory();

        var parser = new CommandParserFactory(mode, formatter, depth);

        var runner = new ConsoleCommandRunner(filesystem, writter, parser.Create());
        runner.Run();
    }
}
