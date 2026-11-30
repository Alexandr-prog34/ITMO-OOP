using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.SymbolFormatter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Parser;

public class TreeListCommandParserLinkTests
{
    [Fact]
    public void Parse_TreeListCommand_ShouldReturnTreeListCommand()
    {
        ITreeFormatter formatter = Substitute.For<ITreeFormatter>();
        var depth = new Depth(1);

        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new TreeListCommandParserLink(formatter, depth);
        string input = "tree list";

        ICommand command = parser.Parse(input, context, writer);

        Assert.NotNull(command);
        Assert.IsType<TreeListCommand>(command);
    }

    [Fact]
    public void Parse_TreeListWithDepth_ShouldReturnTreeListCommand()
    {
        ITreeFormatter formatter = Substitute.For<ITreeFormatter>();
        var depth = new Depth(3);

        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new TreeListCommandParserLink(formatter, depth);
        string input = "tree list -d 3";

        ICommand command = parser.Parse(input, context, writer);

        Assert.NotNull(command);
        Assert.IsType<TreeListCommand>(command);
    }
}
