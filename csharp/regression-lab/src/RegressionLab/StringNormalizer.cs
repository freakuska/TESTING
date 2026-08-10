using System.Text.RegularExpressions;

namespace RegressionLab;

public static class StringNormalizer
{
    // BUGS: ��������� ������������� � �������� �����, ������������� ����������� �� �������������.
    public static string NormalizeProductCode(string? raw)
    {
        if (raw == null) return string.Empty;
        var s = raw.Trim();
        // Bug: ���������� �������������/�������, �� ����������� ��������� �����
        s = Regex.Replace(s, "\s+", "-");
        return s;
    }
}
