namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObject;

public readonly record struct FilePath
{
    public string Value { get; }

    public FilePath(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Путь не может быть пустым или состоять только из пробелов.", nameof(value));

        Value = value;
    }

    public bool IsRooted => Path.IsPathRooted(Value);

    public FilePath Combine(FilePath other)
    {
        return new FilePath(Path.Combine(Value, other.Value));
    }

    public FilePath Normalize()
    {
        return new FilePath(Path.GetFullPath(Value));
    }

    public FilePath TrimEndSeparators()
    {
        string trimmed = Value.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return new FilePath(trimmed);
    }

    public FilePath TrimStartSeparators()
    {
        string trimmed = Value.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return new FilePath(trimmed);
    }

    public override string ToString()
    {
        return Value;
    }
}
