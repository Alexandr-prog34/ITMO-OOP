using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.NotificationFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class NotifyingAdresat : IReceive
{
    private readonly IReceive _innerAdresat;
    private readonly INotifier _notifier;
    private readonly List<string> _keywords;

    public NotifyingAdresat(IReceive inner, INotifier notifier, IEnumerable<string> keywords)
    {
        _innerAdresat = inner;
        _notifier = notifier;
        _keywords = new List<string>(keywords);
    }

    public void Receive(IMessage message)
    {
        foreach (string word in _keywords)
        {
            if (message.Body.Contains(word, StringComparison.OrdinalIgnoreCase))
            {
                _notifier.Notify();
                break;
            }
        }

        _innerAdresat.Receive(message);
    }
}
