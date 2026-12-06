using System.Globalization;

namespace Konyvklub.Cli;

public class EndOfInputException : Exception;

public class ConsoleUi(TextReader input, TextWriter output)
{
    public const string DateFormat = "yyyy-MM-dd";
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm";
    private const string DateHint = "ÉÉÉÉ-HH-NN";
    private const string DateTimeHint = "ÉÉÉÉ-HH-NN ÓÓ:PP";

    public void Title(string text)
    {
        output.WriteLine();
        output.WriteLine($"=== {text} ===");
    }

    public void Info(string text) => output.WriteLine(text);

    public void Error(string text) => output.WriteLine($"Hiba: {text}");

    public int Menu(string title, IReadOnlyList<string> items, string back = "Vissza")
    {
        Title(title);
        for (int i = 0; i < items.Count; i++)
            output.WriteLine($"{i + 1}. {items[i]}");
        output.WriteLine($"0. {back}");
        return ReadInt("Választás", 0, items.Count);
    }

    public T? Pick<T>(string title, IReadOnlyList<T> items, Func<T, string> format) where T : class
    {
        if (items.Count == 0)
        {
            Info("Nincs választható elem.");
            return null;
        }
        int choice = Menu(title, items.Select(format).ToList());
        return choice == 0 ? null : items[choice - 1];
    }

    public void List<T>(string title, IReadOnlyList<T> items, Func<T, string> format)
    {
        Title(title);
        if (items.Count == 0)
            output.WriteLine("Nincs találat.");
        for (int i = 0; i < items.Count; i++)
            output.WriteLine($"{i + 1}. {format(items[i])}");
    }

    public string ReadText(string prompt, bool optional = false)
    {
        while (true)
        {
            string line = ReadLine(prompt + (optional ? " (üresen hagyható)" : ""));
            if (optional || !string.IsNullOrWhiteSpace(line))
                return line.Trim();
            Error("Nem lehet üres.");
        }
    }

    public int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            string line = ReadLine($"{prompt} ({min}-{max})");
            if (int.TryParse(line.Trim(), out int value) && value >= min && value <= max)
                return value;
            Error($"{min} és {max} közötti egész számot adj meg.");
        }
    }

    public DateOnly ReadDate(string prompt) => ReadOptionalDate(prompt, false)!.Value;

    public DateOnly? ReadOptionalDate(string prompt, bool optional = true)
    {
        while (true)
        {
            string line = ReadLine($"{prompt} [{DateHint}]" + (optional ? " (üresen hagyható)" : "")).Trim();
            if (optional && line.Length == 0)
                return null;
            if (DateOnly.TryParseExact(line, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;
            Error($"Rossz formátum, így add meg: {DateHint}");
        }
    }

    public DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            string line = ReadLine($"{prompt} [{DateTimeHint}]").Trim();
            if (DateTime.TryParseExact(line, DateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;
            Error($"Rossz formátum, így add meg: {DateTimeHint}");
        }
    }

    public bool Confirm(string prompt)
    {
        while (true)
        {
            string line = ReadLine(prompt + " (i/n)").Trim().ToLowerInvariant();
            if (line is "i" or "igen") return true;
            if (line is "n" or "nem") return false;
            Error("i vagy n");
        }
    }

    private string ReadLine(string prompt)
    {
        output.Write(prompt + ": ");
        return input.ReadLine() ?? throw new EndOfInputException();
    }
}
