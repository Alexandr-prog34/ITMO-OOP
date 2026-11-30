namespace Itmo.ObjectOrientedProgramming.Lab2.NotificationFolder;

public class SoundNotifier : INotifier
{
    public void Notify()
    {
        Console.Beep();
    }
}
