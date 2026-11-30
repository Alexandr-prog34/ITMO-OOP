using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.TopicFolder;

public class Topic : ITopic
{
    public string Name { get; private set; }

    private readonly List<IReceive> _recipients = new List<IReceive>();

    public Topic(string name, IEnumerable<IReceive> recipients)
    {
        Name = name;
        _recipients.AddRange(recipients);
    }

    public void AddRecipient(IReceive recipient)
    {
        _recipients.Add(recipient);
    }

    public void RemoveRecipient(IReceive recipient)
    {
        _recipients.Remove(recipient);
    }

    public void SendMessage(IMessage message)
    {
        foreach (IReceive recipient in _recipients)
        {
            recipient.Receive(message);
        }
    }
}
