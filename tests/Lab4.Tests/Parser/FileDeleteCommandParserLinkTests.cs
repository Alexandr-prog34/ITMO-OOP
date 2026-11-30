using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Parser;

public class FileDeleteCommandParserLinkTests
{
    [Fact]
    public void Parse_FileDeleteCommand_ShouldReturnFileDeleteCommand()
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new FileDeleteCommandParserLink();
        string input = "file delete test.txt";

        ICommand command = parser.Parse(input, context, writer);

        Assert.NotNull(command);
        Assert.IsType<FileDeleteCommand>(command);
    }

    [Theory]
    [InlineData("file delete")]
    [InlineData("file delete test.txt extra")]
    [InlineData("file remove test.txt")]
    public void Parse_InvalidFormat_ShouldCallNext(string input)
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        ICommandParserLink nextParser = Substitute.For<ICommandParserLink>();
        ICommand expectedCommand = Substitute.For<ICommand>();
        nextParser.Parse(Arg.Any<string>(), Arg.Any<FileSystemContext>(), Arg.Any<IOutputWriter>())
            .Returns(expectedCommand);

        var parser = new FileDeleteCommandParserLink();
        parser.AddNext(nextParser);

        ICommand command = parser.Parse(input, context, writer);

        nextParser.Received(1).Parse(input, context, writer);
    }
}
