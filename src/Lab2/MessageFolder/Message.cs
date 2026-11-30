namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

public class Message : IMessage
{
    public Guid Id { get; } = Guid.NewGuid();

    public string Header { get; }

    public string Body { get; }

    public Importance ImportanceLevel { get; set; }

    public Message(string header, string body, Importance importanceLevel)
    {
        if (string.IsNullOrEmpty(header))
        {
            throw new ArgumentException("Header cannot be null or empty", nameof(header));
        }

        if (string.IsNullOrEmpty(body))
        {
            throw new ArgumentException("Body cannot be null or empty", nameof(body));
        }

        Header = header;
        Body = body;
        ImportanceLevel = importanceLevel;
    }
}
