namespace RegressionLab;

public static class TaxCalculator
{
    // BUGS: ������������ ���������� � �������, ����������� �� ���������.
    public static decimal ComputeAnnualTax(decimal income)
    {
        if (income <= 0) return 0;
        // Bug: ������������� ������ 15% ��� �����������
        return income * 0.15m;
    }
}
