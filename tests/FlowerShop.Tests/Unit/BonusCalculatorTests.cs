using Xunit;

namespace FlowerShop.Tests.Unit;

public class BonusCalculatorTests
{
    private static decimal CalcBonus(decimal amount) => Math.Round(amount * 0.05m, 2);

    [Theory]
    [InlineData(1500.00, 75.00)] // T-01
    [InlineData(0, 0)]           // T-02
    [InlineData(100.00, 5.00)]
    public void CalcBonus_ReturnsExpected(decimal amount, decimal expected)
    {
        var result = CalcBonus(amount);
        Assert.Equal(expected, result);
    }
}