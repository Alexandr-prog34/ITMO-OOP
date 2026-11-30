using Itmo.ObjectOrientedProgramming.Lab2.ArchiverFolder;
using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class ArchiveAdresat : IReceive
{
    private readonly IArchiver _archiv;

    public ArchiveAdresat(IArchiver arch)
    {
        _archiv = arch;
    }

    public void Receive(IMessage message)
    {
        _archiv.Save(message);
    }
}