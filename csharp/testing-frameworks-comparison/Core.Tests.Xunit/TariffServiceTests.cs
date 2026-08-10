using Xunit;
using Core;

namespace Core.Tests.Xunit;

public class TariffServiceTests
{
    [Theory]
    [InlineData("basic", 1, 5)]
    [InlineData("basic", 3, 15)]
    [InlineData("pro", 1, 12)]
    public void CalcPrice_ValidPlans_ReturnsCorrectPrice(string plan, int months, decimal expected)
        => Assert.Equal(expected, TariffService.CalcPrice(plan, months));

    [Fact]
    public void CalcPrice_InvalidPlan_Throws()
        => Assert.Throws<ArgumentException>(() => TariffService.CalcPrice("unknown", 1));

    [Fact]
    public void CalcPrice_InvalidMonths_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => TariffService.CalcPrice("basic", 0));

    [Theory]
    [InlineData("student", 1, 22, 3.2)]
    [InlineData("student", 1, 23, 4)]
    public void CalcPriceWithAgeDiscount_StudentPlan_AppliesDiscount(string plan, int months, int age, decimal expected)
        => Assert.Equal(expected, TariffService.CalcPriceWithAgeDiscount(plan, months, age));
}