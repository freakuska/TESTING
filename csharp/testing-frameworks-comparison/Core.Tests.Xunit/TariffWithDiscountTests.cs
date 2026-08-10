using Moq;
using Xunit;
using Core;

namespace Core.Tests.Xunit;

public class TariffWithDiscountTests
{
    [Fact]
    public void Applies_Discount_From_Provider()
    {
        var mock = new Mock<IDiscountProvider>();
        mock.Setup(m => m.GetDiscount("pro")).Returns(0.1m);
        
        var sut = new TariffWithDiscount(mock.Object);
        var total = sut.Calc("pro", 3, 10m);

        Assert.Equal(27m, total);
        mock.Verify(m => m.GetDiscount("pro"), Times.Once);
    }

    [Fact]
    public void ZeroDiscount_ReturnsFullPrice()
    {
        var mock = new Mock<IDiscountProvider>();
        mock.Setup(m => m.GetDiscount("basic")).Returns(0m);
        
        var sut = new TariffWithDiscount(mock.Object);
        var total = sut.Calc("basic", 2, 5m);

        Assert.Equal(10m, total);
    }
}