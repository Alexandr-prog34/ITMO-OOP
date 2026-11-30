using Itmo.ObjectOrientedProgramming.Lab2.FormatterFolder;
using Itmo.ObjectOrientedProgramming.Lab2.MessageFolder;

namespace Itmo.ObjectOrientedProgramming.Lab2.ArchiverFolder;

public class FormattingArchiver : IArchiver
{
    private readonly IFormatter _formatter;

    public FormattingArchiver(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void Save(IMessage message)
    {
        _formatter.Format(message);
    }
}
