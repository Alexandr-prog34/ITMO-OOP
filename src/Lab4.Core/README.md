# Лабораторная 4. Консольный файловый менеджер

[Все работы](../../README.md) · [Консольное приложение](../Lab4.Presentation) · [Тесты](../../tests/Lab4.Tests)

Приложение поддерживает подключение к локальной файловой системе, навигацию по каталогам, вывод дерева, просмотр, копирование, перемещение, переименование и удаление файлов. Копирование, перемещение, переименование и удаление выполняются в реальной файловой системе.

## Архитектура и выполнение команды

| Часть | Классы и контракты | Ответственность |
| --- | --- | --- |
| Точка входа | [`Program`](../Lab4.Presentation/Program.cs) | Создаёт контекст, консольный вывод, форматтер дерева, фабрику режима и цепочку парсеров. `Lab4.Presentation` ссылается на `Lab4.Core`. |
| Консольный цикл | [`ConsoleCommandRunner`](Parser/ConsoleCommandRunner.cs) | Читает строки из `Console`, обрабатывает справку и выход, передаёт обычный ввод парсеру, выполняет команду и выводит ошибки. Цикл находится в `Lab4.Core`. |
| Разбор ввода | [`ICommandParserService`](Parser/ICommandParserService.cs), [`ICommandParserLink`](Parser/ICommandParserLink.cs), [`ICommandParserFactory`](Parser/ICommandParserFactory.cs), [`CommandParserFactory`](Parser/CommandParserFactory.cs) | Фабрика собирает цепочку из девяти звеньев. Выбранное звено формирует команду из аргументов, текущего контекста и нужных зависимостей. |
| Прикладные операции | [`ICommand`](Commands/ICommand.cs), [реализации команд](Commands) | Каждая операция хранит аргументы в объекте команды и выполняет свой сценарий через `Execute`. |
| Состояние сеанса | [`FileSystemContext`](Context/FileSystemContext.cs) | Хранит корень подключения, текущий локальный путь, выбранный режим и объект файловой системы. Разрешает пути для команд. |
| Выбор режима | [`IModeFactory`](Mods/IModeFactory.cs), [`DefaultModeFactory`](Mods/DefaultModeFactory.cs), [`IMode`](Mods/IMode.cs), [`LocalMode`](Mods/LocalMode.cs) | Фабрика выбирает режим по имени. При подключении режим создаёт реализацию файловой системы. В проекте есть режим `local`. |
| Доступ к файлам | [`IFileSystem`](FileSystem/IFileSystem.cs), [`LocalFileSystem`](FileSystem/LocalFileSystem.cs) | Контракт описывает чтение и перечисление, проверки существования и операции записи. Локальная реализация вызывает методы `System.IO.File` и `System.IO.Directory`. |
| Отображение | [`IOutputWriter`](Writers/IOutputWriter.cs), [`ConsoleOutputWriter`](Writers/ConsoleOutputWriter.cs), [`ITreeFormatter`](SymbolFormatter/ITreeFormatter.cs), [`DefaultTreeFormatter`](SymbolFormatter/DefaultTreeFormatter.cs) | Вывод строк и формат дерева выделены в отдельные контракты. Форматтер по умолчанию задаёт символы файла и каталога и два пробела отступа на уровень. |

`ConsoleCommandRunner` передаёт неизменённую строку, контекст и объект вывода в `ICommandParserService.Parse`. После получения `ICommand` цикл вызывает `Execute` напрямую. `CommandInvoker` тоже реализует вызов `Execute` через метод `Invoke), но в этом сценарии он не используется. Исключения из разбора и выполнения перехватываются на границе консольного цикла. [`CommandInvoker`](Commands/CommandInvoker.cs) · [`ConsoleCommandRunner`](Parser/ConsoleCommandRunner.cs)

## Паттерны и ООП

- **Chain of Responsibility (Цепочка обязанностей).** `CommandParserLinkBase` хранит следующее звено, а `AddNext` добавляет обработчик в конец цепочки. Конкретный парсер проверяет имя операции и форму аргументов. При несовпадении он вызывает `CallNext`. Если обработчики закончились, цепочка выбрасывает `InvalidOperationException`. [`CommandParserLinkBase`](Parser/CommandParserLinkBase.cs)
- **Command (Команда).** Парсер создаёт объект с данными операции, а консольный цикл вызывает его через `ICommand`. Например, `FileCopyCommand` проверяет источник и целевой каталог, сохраняет имя файла и делегирует копирование файловой системе. Соседние операции имеют собственные классы. [`FileCopyCommand`](Commands/FileCopyCommand.cs)
- **Composite (Компоновщик).** `DirectoryComponent` содержит дочерние `IFileSystemComponent`. Его детьми могут быть каталоги и листья `FileComponent`. `TreeBuilder` рекурсивно собирает эту структуру из данных `IFileSystem`. [Компоненты дерева](Components) · [`TreeBuilder`](ForTree/TreeBuilder.cs)
- **Visitor (Посетитель).** Каждый компонент выбирает нужный метод `IFileSystemVisitor` через `Accept`. `RenderTreeVisitor` выводит строку для файла или каталога и сам рекурсивно посещает детей каталога в пределах глубины. Символы и отступы он получает у `ITreeFormatter`. [`IFileSystemVisitor`](Components/IFileSystemVisitor.cs) · [`RenderTreeVisitor`](ForTree/RenderTreeVisitor.cs)
- **Фабрики.** `CommandParserFactory.Create` инкапсулирует сборку цепочки. `DefaultModeFactory.CreateMode` выбирает реализацию `IMode`, а `LocalMode.CreateFileSystem` создаёт `LocalFileSystem`. [`CommandParserFactory`](Parser/CommandParserFactory.cs) · [Фабрики режима](Mods)

Состояние подключения инкапсулировано в `FileSystemContext`, у его свойств закрытые сеттеры. Наследники `CommandParserLinkBase` используют общую реализацию перехода к следующему звену и переопределяют только правила разбора. Цепочка обработчиков и файловое дерево строятся через композицию, а команды и компоненты дерева вызываются полиморфно по своим интерфейсам.

## Пути и глубина

- `FilePath` — неизменяемый `record struct`. Конструктор отклоняет пустые и пробельные строки. Тип оборачивает операции `Path` для проверки корневого пути, объединения и нормализации. [`FilePath`](ValueObject/FilePath.cs)
- `FileSystemContext.Connect` требует путь с признаком `IsRooted`, сбрасывает текущий локальный путь и запрашивает файловую систему у режима. Существование корневой директории при подключении не проверяется. При обработке команд относительные пути вычисляются от текущего каталога, а у путей с ведущим разделителем он убирается перед объединением с корнем подключения. Затем путь нормализуется. [`FileSystemContext`](Context/FileSystemContext.cs)
- `TreeGotoCommand` проверяет существование каталога и сравнивает начало нормализованной строки пути со строкой корня. `LocalDirectoryPath` используется для каталогов назначения при копировании и перемещении. Он проверяет наличие подключения и существование каталога. Эти проверки различаются по операциям и не образуют общей изоляции доступа к файловой системе. [`TreeGotoCommand`](Commands/TreeGotoCommand.cs) · [`LocalDirectoryPath`](ValueObject/LocalDirectoryPath.cs)
- `Depth` — неизменяемый `record struct` с неотрицательным значением. При выводе дерева текущий каталог имеет глубину 0, по умолчанию предел равен 1. `TreeBuilder` ограничивает рекурсию каталогов, а `RenderTreeVisitor` прекращает обход детей на предельной глубине. Поэтому глубина 0 выводит только текущий каталог. [`Depth`](ValueObject/Depth.cs) · [`TreeListCommand`](Commands/TreeListCommand.cs)

При построении дерева ошибки отсутствия доступа или каталога представляются как дочерние элементы с диагностическим текстом. Они выводятся по тем же правилам глубины, что и остальные элементы. [`TreeBuilder`](ForTree/TreeBuilder.cs)

## Операции внутри приложения

| Синтаксис | Класс и действие |
| --- | --- |
| `connect <absolute-path> local` | `ConnectCommand` записывает корень и создаёт файловую систему через режим. |
| `disconnect` | `DisconnectCommand` сбрасывает состояние подключения. |
| `tree goto <path>` | `TreeGotoCommand` изменяет текущий каталог. |
| `tree list [-d <depth>]` | `TreeListCommand` строит и выводит дерево текущего каталога до выбранной глубины. |
| `file show <path>` | `FileShowCommand` читает файл целиком как текст и выводит его через `IOutputWriter`. |
| `file copy <source> <target-directory>` | `FileCopyCommand` копирует файл с исходным именем в существующий каталог и проверяет, что одноимённого файла ещё нет. |
| `file move <source> <target-directory>` | `FileMoveCommand` перемещает файл с исходным именем в существующий каталог с той же проверкой коллизии. |
| `file rename <path> <new-name>` | `FileRenameCommand` проверяет, что имя не содержит разделителей пути и свободно в исходном каталоге. Затем выполняет переименование через `IFileSystem.MoveFile`. |
| `file delete <path>` | `FileDeleteCommand` проверяет существование файла и удаляет его. |
| `help`, `exit` | `ConsoleCommandRunner` показывает справку или завершает цикл. |

Звенья разбивают ввод по пробелам и убирают пустые токены. Кавычки и пути с пробелами не поддерживаются. Имена операций сравниваются без учёта регистра, а имя режима `local` проверяется фабрикой с учётом регистра. Парсер `tree list` использует значение по умолчанию, если форма `-d <целое число>` не распознана. Отрицательное число отклоняется при создании `Depth`. Справка показывает флаг `-m` для `file show`, однако парсер берёт только путь и игнорирует оставшиеся аргументы.

## SOLID

| Принцип | Как проявляется в коде |
| --- | --- |
| SRP | Звено разбирает одну команду, объект команды выполняет операцию, `TreeBuilder` собирает узлы, а `RenderTreeVisitor` отвечает за обход и представление дерева. |
| OCP | Новую операцию можно реализовать в отдельных классах команды и звена, затем зарегистрировать её в `CommandParserFactory`. Символы и отступы можно менять через `ITreeFormatter`, а получателя строк — через `IOutputWriter`. |
| LSP | Цикл принимает любую реализацию `ICommand` и вызывает её через `Execute`. Компоненты дерева одинаково принимают `IFileSystemVisitor`, передавая ему типизированный узел. |
| ISP | Клиент парсера получает `ICommandParserService` с методом `Parse`. Сборка цепочки доступна через расширяющий его `ICommandParserLink`. `IFileSystem` объединяет чтение, навигацию и изменение файлов в одном контракте. |
| DIP | Консольный цикл получает `ICommandParserService` и `IOutputWriter`, построитель дерева — `IFileSystem`, посетитель — `IOutputWriter` и `ITreeFormatter`. Чтение консоли в цикле и сообщение о переходе в `TreeGotoCommand` обращаются к `Console` напрямую. |

## Тесты

xUnit проверяет, что каждое звено создаёт команду нужного типа для подходящей строки. Для многих звеньев проверяется передача неподходящего ввода следующему обработчику. В тестах используются подстановки NSubstitute для зависимостей парсера. Проверки выполняются на уровне отдельных звеньев, без выполнения файловых операций. [Тесты парсеров](../../tests/Lab4.Tests/Parser)
