using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.ProxyLogFilter;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using Itmo.ObjectOrientedProgramming.Lab2.TopicFolder;
using Itmo.ObjectOrientedProgramming.Lab2.UserFolder;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.FilterTests;

public class ImportanceFilterTests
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

    [Fact]
    public void Two_Adresat_WithOneFilter()
    {
        var usr1 = new User("User1");
        var usr2 = new User("User2");
        var usradresat1 = new UserAdresat(usr1);
        var usradresat2 = new UserAdresat(usr2);

        var filterusr1 = new ImportanceFilterProxy(usradresat1, new Importance.Medium());
        var messageLow = new Message("Low", "Body", new Importance.Low());

        var topic = new Topic("Topic", new IReceive[] { filterusr1, usradresat2 });

        topic.SendMessage(messageLow);

        Assert.Null(usr1.GetMessageStatus(messageLow));
        Assert.NotNull(usr2.GetMessageStatus(messageLow));
    }
}