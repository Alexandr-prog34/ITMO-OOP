using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.ArchiverFolder;

public interface IArchiver
{
    void Save(IMessage message);
}