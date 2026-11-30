using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Parser;

public class FileRenameCommandParserLinkTests
{
    [Fact]
    public void Parse_FileRenameCommand_ShouldReturnFileRenameCommand()
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        var parser = new FileRenameCommandParserLink();
        string input = "file rename oldname.txt newname.txt";

        ICommand command = parser.Parse(input, context, writer);

        Assert.NotNull(command);
        Assert.IsType<FileRenameCommand>(command);
    }

    [Theory]
    [InlineData("file rename")]
    [InlineData("file rename oldname.txt")]
    [InlineData("file rename oldname.txt newname.txt extra")]
    public void Parse_InvalidFormat_ShouldCallNext(string input)
    {
        FileSystemContext context = Substitute.For<FileSystemContext>();
        IOutputWriter writer = Substitute.For<IOutputWriter>();

        ICommandParserLink nextParser = Substitute.For<ICommandParserLink>();
        ICommand expectedCommand = Substitute.For<ICommand>();
        nextParser.Parse(Arg.Any<string>(), Arg.Any<FileSystemContext>(), Arg.Any<IOutputWriter>())
            .Returns(expectedCommand);

        var parser = new FileRenameCommandParserLink();
        parser.AddNext(nextParser);

        ICommand command = parser.Parse(input, context, writer);

        nextParser.Received(1).Parse(input, context, writer);
    }
}
