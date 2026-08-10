namespace RegressionLab;

public static class TaxCalculator
{
    public static decimal ComputeAnnualTax(decimal income)
    {
        if (income <= 0) return 0;
        return Math.Min(income * 0.10m, 25_000m);
    }
}
