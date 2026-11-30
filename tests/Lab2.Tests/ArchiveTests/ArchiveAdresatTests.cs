using Itmo.ObjectOrientedProgramming.Lab2.ArchiverFolder;
using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.ArchiveTests;

public class ArchiveAdresatTests
{
    [Fact]
    public void When_SavingMessageToArchiveAdresat_Then_ArchiverSaveCalled()
    {
        IArchiver mockArchiver = Substitute.For<IArchiver>();
        var archiveAdresat = new ArchiveAdresat(mockArchiver);
        var message = new Message("Заголовок", "Текст", new Importance.Medium());

        archiveAdresat.Receive(message);

        mockArchiver.Received(1).Save(message);
    }
}