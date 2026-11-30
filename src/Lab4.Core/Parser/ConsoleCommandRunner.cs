using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Context;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parser;

public class ConsoleCommandRunner
{
    private readonly FileSystemContext _context;
    private readonly IOutputWriter _writer;
    private readonly ICommandParserService _parser;

    public ConsoleCommandRunner(
        FileSystemContext context,
        IOutputWriter writer,
        ICommandParserService parser)
    {
        _context = context;
        _writer = writer;
        _parser = parser;
    }

    public void Run()
    {
        PrintHelp();   // показ при старте

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
                break;

            if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                break;

            if (string.Equals(input, "help", StringComparison.OrdinalIgnoreCase))
            {
                PrintHelp();
                continue;
            }

            try
            {
                ICommand command = _parser.Parse(input, _context, _writer);
                command.Execute();
            }
            catch (InvalidOperationException ex)
            {
                _writer.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                _writer.WriteLine($"Непредвиденная ошибка: {ex.Message}");
            }
        }
    }

    private void PrintHelp()
    {
        _writer.WriteLine("Доступные команды:");
        _writer.WriteLine("  connect [Path] [Mode]        - подключиться к файловой системе");
        _writer.WriteLine("  disconnect                   - отключиться от файловой системы");
        _writer.WriteLine("  tree goto [Path]             - сменить текущую директорию");
        _writer.WriteLine("  tree list {-d Depth}         - вывести дерево файлов/директорий");
        _writer.WriteLine("  file show [Path] {-m Mode}   - показать содержимое файла");
        _writer.WriteLine("  file move [Src] [DstDir]     - переместить файл в директорию");
        _writer.WriteLine("  file copy [Src] [DstDir]     - скопировать файл в директорию");
        _writer.WriteLine("  file delete [Path]           - удалить файл");
        _writer.WriteLine("  file rename [Path] [Name]    - переименовать файл");
        _writer.WriteLine("  help                         - показать это сообщение");
        _writer.WriteLine("  exit                         - выйти из программы");
        _writer.WriteLine(string.Empty);
    }
}
