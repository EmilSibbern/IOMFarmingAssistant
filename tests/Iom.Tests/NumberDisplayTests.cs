using Iom.Core;

namespace Iom.Tests;

public class NumberDisplayTests
{
    [Theory]
    [InlineData(0, "0")]
    [InlineData(999.999, "1K")]
    [InlineData(999999000, "1B")]
    [InlineData(-1250000, "-1.25M")]
    [InlineData(23040, "23.04K")]
    [InlineData(1e12, "1T")]
    [InlineData(1e15, "1Qa")]
    [InlineData(1e18, "1Qi")]
    [InlineData(1e21, "1Sx")]
    [InlineData(1e24, "1Sp")]
    [InlineData(1e33, "1Dc")]
    [InlineData(1e36, "1aa")]
    [InlineData(1e39, "1ab")]
    [InlineData(double.MaxValue, "179.77dm")]
    [InlineData(double.Epsilon, "4.94E-324")]
    [InlineData(double.PositiveInfinity, "—")]
    public void DefaultsUseGamingWithTwoPlaces(double value, string expected) =>
        Assert.Equal(expected, new NumberDisplay().Format(value));

    [Theory]
    [InlineData(Notation.Gaming, 0, 1500, "2K")]
    [InlineData(Notation.Gaming, 1, 1234, "1.2K")]
    [InlineData(Notation.Gaming, 3, 1234, "1.234K")]
    [InlineData(Notation.Scientific, 2, 1.2e12, "1.2E+12")]
    [InlineData(Notation.Scientific, 0, 999, "1E+3")]
    [InlineData(Notation.Scientific, 3, 0.0001234, "1.234E-4")]
    [InlineData(Notation.Standard, 0, 1000000, "1,000,000")]
    [InlineData(Notation.Standard, 2, 12345.6, "12,345.6")]
    [InlineData(Notation.Standard, 3, 0.00001, "1E-5")]
    public void AppliesPrecision(Notation mode, int places, double value, string expected) =>
        Assert.Equal(expected, new NumberDisplay(mode, places).Format(value));
}
