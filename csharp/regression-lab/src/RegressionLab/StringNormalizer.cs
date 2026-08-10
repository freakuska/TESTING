using System.Text.RegularExpressions;

namespace RegressionLab;

public static class StringNormalizer
{
    public static string NormalizeProductCode(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;

        var normalized = raw.Trim().ToUpperInvariant();
        normalized = Regex.Replace(normalized, "[^A-Z0-9]+", "-");
        return normalized.Trim('-');
    }
}
