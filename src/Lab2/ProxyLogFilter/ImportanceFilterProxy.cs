using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.ProxyLogFilter;

public class ImportanceFilterProxy : IReceive
{
    private readonly IReceive _realRecipient;
    private readonly Importance _importanceThreshold;

    public ImportanceFilterProxy(IReceive realRecipient, Importance importanceThreshold)
    {
        _realRecipient = realRecipient;
        _importanceThreshold = importanceThreshold;
    }

    public void Receive(IMessage message)
    {
        if (message.ImportanceLevel.IsHigherOrEqual(_importanceThreshold))
        {
            _realRecipient.Receive(message);
        }
        else
        {
            Console.WriteLine($"Message '{message.Header}' with importance {message.ImportanceLevel} was filtered out.");
        }
    }
}