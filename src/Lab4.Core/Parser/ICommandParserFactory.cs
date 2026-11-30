namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public interface ICommandParserFactory
{
    ICommandParserService Create();
}