using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.TopicFolder;

public interface ITopic
{
    void SendMessage(IMessage message);
}