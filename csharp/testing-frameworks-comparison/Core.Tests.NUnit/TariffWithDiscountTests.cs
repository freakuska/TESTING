using Moq;
using NUnit.Framework;
using Core;

namespace Core.Tests.NUnit;

[TestFixture]
public class TariffWithDiscountTests
{
    [Test]
    public void Applies_Discount_From_Provider()
    {
        var mock = new Mock<IDiscountProvider>();
        mock.Setup(m => m.GetDiscount("pro")).Returns(0.1m);
        
        var sut = new TariffWithDiscount(mock.Object);
        var total = sut.Calc("pro", 3, 10m);

        Assert.That(total, Is.EqualTo(27m));
        mock.Verify(m => m.GetDiscount("pro"), Times.Once);
    }

    [Test]
    public void ZeroDiscount_ReturnsFullPrice()
    {
        var mock = new Mock<IDiscountProvider>();
        mock.Setup(m => m.GetDiscount("basic")).Returns(0m);
        
        var sut = new TariffWithDiscount(mock.Object);
        var total = sut.Calc("basic", 2, 5m);

        Assert.That(total, Is.EqualTo(10m));
    }
}