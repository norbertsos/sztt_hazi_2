namespace Konyvklub.Core.Data;

public class DataLoadException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public DataLoadException(IReadOnlyList<string> errors)
        : base("Hibás bemeneti fájl:" + Environment.NewLine + string.Join(Environment.NewLine, errors.Select(e => " - " + e)))
    {
        Errors = errors;
    }

    public DataLoadException(string error) : this(new[] { error }) { }
}
