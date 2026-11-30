namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public interface ICommandParserLink : ICommandParserService
{
    ICommandParserLink AddNext(ICommandParserLink nextCommand);
}
