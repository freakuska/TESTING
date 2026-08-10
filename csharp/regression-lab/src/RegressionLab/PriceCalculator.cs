namespace RegressionLab;

public static class PriceCalculator
{
    public static decimal CalculateFinal(decimal netPrice, decimal vatRate, decimal discountPercent)
    {
        if (netPrice < 0) throw new ArgumentOutOfRangeException(nameof(netPrice));
        if (vatRate < 0) throw new ArgumentOutOfRangeException(nameof(vatRate));
        if (discountPercent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(discountPercent));

        var discountedNet = netPrice * (1 - discountPercent / 100m);
        var finalPrice = discountedNet * (1 + vatRate);
        return Math.Round(finalPrice, 2, MidpointRounding.AwayFromZero);
    }
}
