using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Parser;

public class DisconnectCommandParserLinkTests
{
    [Fact]
    public void Parse_DisconnectCommand_ShouldReturnDisconnectCommand()
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new DisconnectCommandParserLink();
        string input = "disconnect";

        ICommand command = parser.Parse(input, context, writer);

        Assert.NotNull(command);
        Assert.IsType<DisconnectCommand>(command);
    }

    [Theory]
    [InlineData("disconnect extra")]
    [InlineData("disconnec")]
    [InlineData("connect")]
    public void Parse_InvalidFormat_ShouldCallNext(string input)
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        ICommandParserLink nextParser = Substitute.For<ICommandParserLink>();
        ICommand expectedCommand = Substitute.For<ICommand>();
        nextParser.Parse(Arg.Any<string>(), Arg.Any<FileSystemContext>(), Arg.Any<IOutputWriter>())
            .Returns(expectedCommand);

        var parser = new DisconnectCommandParserLink();
        parser.AddNext(nextParser);

        ICommand command = parser.Parse(input, context, writer);

        Assert.Equal(expectedCommand, command);
        nextParser.Received(1).Parse(input, context, writer);
    }
}
