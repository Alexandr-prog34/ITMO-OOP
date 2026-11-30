using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterFolder;

public class FileFormatter : IFormatter
{
    private readonly string _filePath;

    public FileFormatter(string filePath = "archived_messages.md")
    {
        _filePath = filePath;
    }

    public IMessage Format(IMessage message)
    {
        string formattedMessage = $"# {message.Header}\n\n{new string('=', message.Header.Length)}\n\n{message.Body}\n\n**Importance Level**: {message.ImportanceLevel}\n";

        File.AppendAllText(_filePath, formattedMessage);

        Console.WriteLine($"Formatted message saved to file: {_filePath}");

        return message;
    }
}
