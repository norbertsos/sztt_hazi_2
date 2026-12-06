namespace Konyvklub.Core.Data;

public static class IsbnRules
{
    public static string Normalize(string isbn) => new string(isbn.Where(c => c != '-' && c != ' ').ToArray()).ToUpperInvariant();

    public static bool IsValid(string isbn)
    {
        string s = Normalize(isbn);
        if (s.Length == 13) return s.All(char.IsAsciiDigit);
        if (s.Length == 10) return s[..9].All(char.IsAsciiDigit) && (char.IsAsciiDigit(s[9]) || s[9] == 'X');
        return false;
    }
}
