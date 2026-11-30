using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterFolder;

public interface IFormatter
{
    IMessage Format(IMessage message);
}