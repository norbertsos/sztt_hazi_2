namespace Konyvklub.Core.Services;

internal static class Guard
{
    public static string Text(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new BusinessRuleException($"A(z) {field} nem lehet üres.");
        return value.Trim();
    }
}
