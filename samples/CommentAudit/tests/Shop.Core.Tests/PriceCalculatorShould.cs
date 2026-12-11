using Shop.Core;

namespace Shop.Core.Tests;

public sealed class PriceCalculatorShould
{
    private readonly PriceCalculator _calculator = new();

    [Fact]
    public void AddVatToUkOrders() =>
        Assert.Equal(120.00m, _calculator.Total(new Order("GB", 100m)));

    [Fact]
    public void LeaveOtherOrdersUntaxed() =>
        Assert.Equal(100.00m, _calculator.Total(new Order("FR", 100m)));

    [Fact]
    public void RoundToTwoDecimalPlaces() =>
        Assert.Equal(12.35m, _calculator.Total(new Order("FR", 12.346m)));
}
