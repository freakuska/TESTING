using Microsoft.VisualStudio.TestTools.UnitTesting;
using Core;

namespace Core.Tests.MSTest
{
    [TestClass]
    public class TariffServiceTests
    {
        [DataTestMethod]
        [DataRow("basic", 1, 5.0)]
        [DataRow("basic", 3, 15.0)]
        [DataRow("pro", 1, 12.0)]
        [DataRow("pro", 2, 24.0)]
        [DataRow("enterprise", 1, 25.0)]
        [DataRow("student", 1, 4.0)]
        public void CalcPrice_ValidPlans_ReturnsCorrectPrice(string plan, int months, double expected)
        {
            // Приведение expected к decimal (в тестах может быть double)
            Assert.AreEqual((decimal)expected, TariffService.CalcPrice(plan, months));
        }

        [TestMethod]
        public void CalcPrice_InvalidPlan_Throws()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                TariffService.CalcPrice("unknown", 1));
        }

        [TestMethod]
        public void CalcPrice_InvalidMonths_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                TariffService.CalcPrice("basic", 0));
        }

        [DataTestMethod]
        [DataRow("student", 1, 22, 3.2)]
        [DataRow("student", 1, 23, 4.0)]
        [DataRow("student", 2, 20, 6.4)]
        public void CalcPriceWithAgeDiscount_StudentPlan_AppliesDiscount(string plan, int months, int age, double expected)
        {
            Assert.AreEqual((decimal)expected, TariffService.CalcPriceWithAgeDiscount(plan, months, age));
        }
    }
}
