using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterFolder;

public class ConsoleFormatter : IFormatter
{
    public IMessage Format(IMessage message)
    {
        return new Message(header: $"### {message.Header}", body: $"***{message.Body}***", importanceLevel: message.ImportanceLevel);
    }
}
