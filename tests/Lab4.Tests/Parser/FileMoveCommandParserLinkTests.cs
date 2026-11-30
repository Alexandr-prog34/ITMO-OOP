using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Parser;

public class FileMoveCommandParserLinkTests
{
    [Fact]
    public void Parse_FileMoveCommand_ShouldReturnFileMoveCommand()
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new FileMoveCommandParserLink();
        string input = "file move source.txt dest_dir";

        ICommand command = parser.Parse(input, context, writer);

        Assert.NotNull(command);
        Assert.IsType<FileMoveCommand>(command);
    }

    [Theory]
    [InlineData("file move")]
    [InlineData("file move source.txt")]
    [InlineData("file move source.txt dest extra")]
    [InlineData("file copy source.txt dest")]
    public void Parse_InvalidFormat_ShouldCallNext(string input)
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        ICommandParserLink nextParser = Substitute.For<ICommandParserLink>();
        ICommand expectedCommand = Substitute.For<ICommand>();
        nextParser.Parse(Arg.Any<string>(), Arg.Any<FileSystemContext>(), Arg.Any<IOutputWriter>())
            .Returns(expectedCommand);

        var parser = new FileMoveCommandParserLink();
        parser.AddNext(nextParser);

        ICommand command = parser.Parse(input, context, writer);

        nextParser.Received(1).Parse(input, context, writer);
    }
}
