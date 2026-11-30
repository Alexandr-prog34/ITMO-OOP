using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using Itmo.ObjectOrientedProgramming.Lab2.UserFolder;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.UserTests;

public class UserMessageStatusTests
{
    [Fact]
    public void When_UserReceivesMessage_Then_MessageSavedAsUnread()
    {
        var usr = new User("TestUser");
        var adresusr = new UserAdresat(usr);
        var mesg = new Message("Head", "Body", new Importance.Low());

        adresusr.Receive(mesg);
        MessageStatus? status = usr.GetMessageStatus(mesg);

        Assert.NotNull(status);
        Assert.IsType<MessageStatus.Unread>(status);
    }

    [Fact]
    public void When_MarkingUnreadMessageAsRead_Then_StatusChanges()
    {
        var usr = new User("TestUser2");
        var adresusr = new UserAdresat(usr);
        var mesg = new Message("Head", "Body", new Importance.Low());

        adresusr.Receive(mesg);
        MessageStatus? before = usr.GetMessageStatus(mesg);
        usr.MarkAsRead(mesg);
        MessageStatus? after = usr.GetMessageStatus(mesg);

        Assert.NotNull(before);
        Assert.IsType<MessageStatus.Unread>(before);

        Assert.NotNull(after);
        Assert.IsType<MessageStatus.AlreadyRead>(after);
    }

    [Fact]
    public void When_MarkingAlreadyReadMessageAsRead_Then_ThrowsException()
    {
        var usr = new User("TestUser3");
        var adresusr = new UserAdresat(usr);
        var mesg = new Message("Head", "Body", new Importance.Low());
        adresusr.Receive(mesg);
        usr.MarkAsRead(mesg);

        Assert.Throws<InvalidOperationException>(() => usr.MarkAsRead(mesg));
    }
}