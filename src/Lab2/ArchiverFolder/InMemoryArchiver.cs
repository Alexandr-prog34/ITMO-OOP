using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.ArchiverFolder;

public class InMemoryArchiver : IArchiver
{
    private readonly List<IMessage> _archivedMessages = new List<IMessage>();

    public void Save(IMessage message)
    {
        _archivedMessages.Add(message);
    }
}