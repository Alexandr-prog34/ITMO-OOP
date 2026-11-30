using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.ProxyLogFilter;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.ProxyTests;

public class LoggingProxyTests
{
    [Fact]
    public void When_AdresatWithLoggingConfigured_Then_LogIsWrittenOnMessageReceipt()
    {
        ILogger mockLogger = Substitute.For<ILogger>();
        IReceive mockAdresat = Substitute.For<IReceive>();
        var message = new Message("Заголовок", "Текст", new Importance.Medium());
        var loggingAdresat = new LoggingProxy(mockAdresat, mockLogger);

        loggingAdresat.Receive(message);

        mockLogger.Received(2).Log(Arg.Any<string>());
    }
}