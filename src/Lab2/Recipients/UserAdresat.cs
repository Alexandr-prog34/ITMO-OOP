using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.UserFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class UserAdresat : IReceive
{
    private readonly IUser _user;

    public UserAdresat(IUser usr)
    {
        _user = usr;
    }

    public void Receive(IMessage message)
    {
        _user.GetMessage(message);
    }
}