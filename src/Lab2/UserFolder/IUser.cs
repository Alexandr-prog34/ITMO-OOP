using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.UserFolder;

public interface IUser
{
    string Name { get; }

    void GetMessage(IMessage message);

    void MarkAsRead(IMessage message);

    MessageStatus? GetMessageStatus(IMessage message);
}