using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Parser;

public class FileShowCommandParserLinkTests
{
    [Fact]
    public void Parse_FileShowCommand_ShouldReturnFileShowCommand()
    {
        // Arrange
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new FileShowCommandParserLink();
        string input = "file show test.txt";

        // Act
        ICommand command = parser.Parse(input, context, writer);

        // Assert
        Assert.NotNull(command);
        Assert.IsType<FileShowCommand>(command);
    }

    [Fact]
    public void Parse_FileShowWithMode_ShouldReturnFileShowCommand()
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new FileShowCommandParserLink();
        string input = "file show test.txt -m console";

        ICommand command = parser.Parse(input, context, writer);

        Assert.NotNull(command);
        Assert.IsType<FileShowCommand>(command);
    }

    [Theory]
    [InlineData("file show")]
    [InlineData("file")]
    [InlineData("show test.txt")]
    [InlineData("file copy test.txt dest")]
    public void Parse_InvalidFormat_ShouldCallNext(string input)
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        ICommandParserLink nextParser = Substitute.For<ICommandParserLink>();
        ICommand expectedCommand = Substitute.For<ICommand>();
        nextParser.Parse(Arg.Any<string>(), Arg.Any<FileSystemContext>(), Arg.Any<IOutputWriter>())
            .Returns(expectedCommand);

        var parser = new FileShowCommandParserLink();
        parser.AddNext(nextParser);

        ICommand command = parser.Parse(input, context, writer);

        nextParser.Received(1).Parse(input, context, writer);
    }
}
