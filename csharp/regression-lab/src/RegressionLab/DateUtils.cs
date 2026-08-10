namespace RegressionLab;

public static class DateUtils
{
    // BUGS: ��� ������������ ��������������� ����������; ���������� ������������� ����������; ��������� ������.
    public static int OverlapMinutes(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
    {
        var start = start1 > start2 ? start1 : start2;
        var end = end1 < end2 ? end1 : end2;
        // Bug: ���������� ������������� �������� � ��������� � ������� �������
        return (int)Math.Ceiling((end - start).TotalMinutes);
    }
}
