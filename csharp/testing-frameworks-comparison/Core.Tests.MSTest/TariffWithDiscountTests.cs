using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Core;

namespace Core.Tests.MSTest;

[TestClass]
public class TariffWithDiscountTests
{
    [TestMethod]
    public void Calc_AppliesDiscount_FromProvider()
    {
        var mock = new Mock<IDiscountProvider>();
        mock.Setup(m => m.GetDiscount("pro")).Returns(0.1m);
        
        var sut = new TariffWithDiscount(mock.Object);
        var total = sut.Calc("pro", 3, 10m);

        Assert.AreEqual(27m, total);
        mock.Verify(m => m.GetDiscount("pro"), Times.Once);
    }

    [TestMethod]
    public void Calc_ZeroDiscount_ReturnsFullPrice()
    {
        var mock = new Mock<IDiscountProvider>();
        mock.Setup(m => m.GetDiscount("basic")).Returns(0m);
        
        var sut = new TariffWithDiscount(mock.Object);
        var total = sut.Calc("basic", 2, 5m);

        Assert.AreEqual(10m, total);
    }

    [TestMethod]
    public void Calc_InvalidMonths_ThrowsException()
    {
        var mock = new Mock<IDiscountProvider>();
        var sut = new TariffWithDiscount(mock.Object);

        Assert.ThrowsException<ArgumentOutOfRangeException>(() 
            => sut.Calc("basic", 0, 5m));
    }
}