namespace Core
{
    public static class TariffService
    {
        public static decimal CalcPrice(string plan, int months)
        {
            if (string.IsNullOrWhiteSpace(plan))
                throw new ArgumentException("Plan cannot be null or empty.", nameof(plan));
            if (months <= 0)
                throw new ArgumentOutOfRangeException(nameof(months), "Months must be greater than zero.");

            switch (plan.ToLowerInvariant())
            {
                case "basic": return 5m * months;
                case "pro": return 12m * months;
                case "enterprise": return 25m * months;
                case "student": return 4m * months;
                default: throw new ArgumentException("Unknown plan", nameof(plan));
            }
        }

        public static decimal CalcPriceWithAgeDiscount(string plan, int months, int age)
        {
            var basePrice = CalcPrice(plan, months);
            if (plan.ToLowerInvariant() == "student" && age < 23)
                return basePrice * 0.8m; // ������ 20% ��� ����������

            return basePrice;
        }
    }
}
