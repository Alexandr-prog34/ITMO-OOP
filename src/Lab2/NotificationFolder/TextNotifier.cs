namespace Itmo.ObjectOrientedProgramming.Lab2.NotificationFolder;

public class TextNotifier : INotifier
{
    private readonly string _message;

    public TextNotifier(string message)
    {
        _message = message;
    }

    public void Notify()
    {
        Console.WriteLine(_message);
    }
}
