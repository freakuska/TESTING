using NUnit.Framework;
using Core;

namespace Core.Tests.NUnit;

[TestFixture]
public class TariffServiceTests
{
    [TestCase("basic", 1, 5)]
    [TestCase("basic", 3, 15)]
    [TestCase("pro", 1, 12)]
    public void CalcPrice_ValidPlans_ReturnsCorrectPrice(string plan, int months, decimal expected)
        => Assert.That(TariffService.CalcPrice(plan, months), Is.EqualTo(expected));

    [Test]
    public void CalcPrice_InvalidPlan_Throws()
        => Assert.Throws<ArgumentException>(() => TariffService.CalcPrice("unknown", 1));

    [Test]
    public void CalcPrice_InvalidMonths_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => TariffService.CalcPrice("basic", 0));

    [TestCase("student", 1, 22, 3.2)]
    [TestCase("student", 1, 23, 4)]
    public void CalcPriceWithAgeDiscount_StudentPlan_AppliesDiscount(string plan, int months, int age, decimal expected)
        => Assert.That(TariffService.CalcPriceWithAgeDiscount(plan, months, age), Is.EqualTo(expected));
}