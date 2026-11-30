using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.UserFolder;

public sealed class User : IUser
{
    private readonly List<UserMessage> _messages = new List<UserMessage>();

    public string Name { get; private set; }

    public User(string name)
    {
        Name = name;
    }

    public void GetMessage(IMessage message)
    {
        var userMessage = new UserMessage(message, new MessageStatus.Unread());
        _messages.Add(userMessage);
    }

    public void MarkAsRead(IMessage message)
    {
        if (message == null)
        {
            throw new ArgumentNullException(nameof(message), "Сообщение не может быть null");
        }

        UserMessage? targetUserMessage = null;

        foreach (UserMessage userMessage in _messages)
        {
            if (userMessage.Message.Id == message.Id)
            {
                targetUserMessage = userMessage;
                break;
            }
        }

        if (targetUserMessage == null)
        {
            throw new InvalidOperationException($"Пользователь {Name} не получал сообщение '{message.Header}'");
        }

        if (targetUserMessage.Status is MessageStatus.AlreadyRead)
        {
            throw new InvalidOperationException($"Сообщение '{message.Header}' уже прочитано");
        }

        targetUserMessage.Status = new MessageStatus.AlreadyRead();
    }

    public int GetCountMessages() => _messages.Count;

    public MessageStatus? GetMessageStatus(IMessage message)
    {
        if (message == null) return null;

        foreach (UserMessage userMessage in _messages)
        {
            if (userMessage.Message.Id == message.Id)
            {
                return userMessage.Status;
            }
        }

        return null;
    }
}
