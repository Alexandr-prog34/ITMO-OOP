using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public interface IReceive
{
    void Receive(IMessage message);
}
