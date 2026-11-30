using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class GroupAdresat : IReceive
{
    private readonly List<IReceive> _recipients = new List<IReceive>();

    public void AddRecipient(IReceive recipient)
    {
        _recipients.Add(recipient);
    }

    public void RemoveRecipient(IReceive recipient)
    {
        _recipients.Remove(recipient);
    }

    public void Receive(IMessage message)
    {
        foreach (IReceive recipient in _recipients)
        {
            recipient.Receive(message);
        }
    }
}
