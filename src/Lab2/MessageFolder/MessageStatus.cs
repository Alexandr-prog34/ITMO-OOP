namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

public abstract record MessageStatus
{
    private MessageStatus() { }

    public sealed record Unread : MessageStatus;

    public sealed record AlreadyRead : MessageStatus;
}
