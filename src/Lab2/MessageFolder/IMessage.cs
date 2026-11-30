namespace Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

public interface IMessage
{
    Guid Id { get; }

    string Header { get; }

    string Body { get; }

    Importance ImportanceLevel { get; set; }
}