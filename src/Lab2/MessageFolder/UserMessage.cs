namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

public class UserMessage
{
    public IMessage Message { get; private set; }

    public MessageStatus Status { get; set; }

    public UserMessage(IMessage message, MessageStatus status)
    {
        Message = message;
        Status = status;
    }
}
