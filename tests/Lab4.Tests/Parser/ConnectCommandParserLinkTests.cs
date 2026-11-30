using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Parser;

public class ConnectCommandParserLinkTests
{
    [Fact]
    public void Parse_ConnectCommand_ShouldReturnConnectCommand()
    {
        IModeFactory modeFactory = Substitute.For<IModeFactory>();
        IMode mode = Substitute.For<IMode>();
        modeFactory.CreateMode("local").Returns(mode);

        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new ConnectCommandParserLink(modeFactory);
        string input = "connect C:\\path local";

        ICommand command = parser.Parse(input, context, writer);

        Assert.NotNull(command);
        Assert.IsType<ConnectCommand>(command);
    }

    [Fact]
    public void Parse_InvalidFormat_ShouldCallNext()
    {
        IModeFactory modeFactory = Substitute.For<IModeFactory>();
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        ICommandParserLink nextParser = Substitute.For<ICommandParserLink>();
        ICommand expectedCommand = Substitute.For<ICommand>();
        nextParser.Parse(Arg.Any<string>(), Arg.Any<FileSystemContext>(), Arg.Any<IOutputWriter>())
            .Returns(expectedCommand);

        var parser = new ConnectCommandParserLink(modeFactory);
        parser.AddNext(nextParser);
        string input = "invalid command";

        ICommand command = parser.Parse(input, context, writer);

        Assert.Equal(expectedCommand, command);
        nextParser.Received(1).Parse(input, context, writer);
    }

    [Theory]
    [InlineData("connect")]
    [InlineData("connect C:\\path")]
    [InlineData("connect C:\\path mode extra")]
    public void Parse_WrongArgumentCount_ShouldCallNext(string input)
    {
        IModeFactory modeFactory = Substitute.For<IModeFactory>();
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        ICommandParserLink nextParser = Substitute.For<ICommandParserLink>();
        ICommand expectedCommand = Substitute.For<ICommand>();
        nextParser.Parse(Arg.Any<string>(), Arg.Any<FileSystemContext>(), Arg.Any<IOutputWriter>())
            .Returns(expectedCommand);

        var parser = new ConnectCommandParserLink(modeFactory);
        parser.AddNext(nextParser);

        ICommand command = parser.Parse(input, context, writer);

        nextParser.Received(1).Parse(input, context, writer);
    }
}
