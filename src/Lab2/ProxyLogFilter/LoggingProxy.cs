using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.ProxyLogFilter;

public class LoggingProxy : IReceive
{
    private readonly IReceive _target;
    private readonly ILogger _logger;

    public LoggingProxy(IReceive target, ILogger logger)
    {
        _target = target;
        _logger = logger;
    }

    public void Receive(IMessage message)
    {
        _logger.Log($"Начало обработки сообщения: {message.Header}");

        try
        {
            _target.Receive(message);
            _logger.Log($"Сообщение '{message.Header}' успешно обработано");
        }
        catch (Exception ex)
        {
            _logger.Log($"Ошибка при обработке сообщения '{message.Header}': {ex.Message}");
            throw;
        }
    }
}