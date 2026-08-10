namespace RegressionLab;

public static class PriceCalculator
{
    // BUGS: 1) ��� ����������� �� ������ 2) ���������� ���������� (ToEven) � 3) ��������� ��������� ������� �������� ������.
    public static decimal CalculateFinal(decimal netPrice, decimal vatRate, decimal discountPercent)
    {
        // Bug: ����������� ��������
        decimal vat = netPrice * vatRate;
        decimal gross = netPrice + vat;
        decimal afterDiscount = gross * (1 - discountPercent / 100m);
        // Bug: ���������� ToEven
        return Math.Round(afterDiscount, 2, MidpointRounding.ToEven);
    }
}
