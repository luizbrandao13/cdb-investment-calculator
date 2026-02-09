using Cdb.Application;
using Cdb.Domain;
using Xunit;

namespace Cdb.Tests;

public class CdbCalculatorTests
{
    [Fact]
    public void GetMonthlyRate_EqualsCdiTimesTb()
    {
        decimal rate = CdbCalculator.GetMonthlyRate();
        Assert.Equal(CdbConstants.CdiMonthly * CdbConstants.Tb, rate);
        Assert.Equal(0.009m * 1.08m, rate);
    }

    [Fact]
    public void GetFactor_EqualsOnePlusMonthlyRate()
    {
        decimal factor = CdbCalculator.GetFactor();
        Assert.Equal(1 + CdbCalculator.GetMonthlyRate(), factor);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(6)]
    [InlineData(12)]
    [InlineData(24)]
    [InlineData(25)]
    public void Calculate_CompoundGrowth_IncreasesWithMonths(int months)
    {
        decimal vi = 1000m;
        var (gross, net, taxRate) = CdbCalculator.Calculate(vi, months);
        Assert.True(gross > vi);
        Assert.True(net > vi);
        Assert.True(net < gross);
    }

    [Fact]
    public void Calculate_TwoMonths_MatchesManualFactorSquared()
    {
        decimal vi = 1000m;
        decimal factor = CdbCalculator.GetFactor();
        decimal expectedGross = vi * factor * factor;
        var (gross, _, _) = CdbCalculator.Calculate(vi, 2);
        Assert.Equal(Math.Round(expectedGross, 2, MidpointRounding.AwayFromZero), gross);
    }

    [Theory]
    [InlineData(6, 0.225)]
    [InlineData(7, 0.20)]
    [InlineData(12, 0.20)]
    [InlineData(13, 0.175)]
    [InlineData(24, 0.175)]
    [InlineData(25, 0.15)]
    [InlineData(600, 0.15)]
    public void GetTaxRate_Boundaries_ReturnsExpectedRate(int months, decimal expectedRate)
    {
        Assert.Equal(expectedRate, CdbCalculator.GetTaxRate(months));
    }

    [Fact]
    public void Calculate_TaxAndNet_NetEqualsGrossMinusTaxOnProfit()
    {
        decimal vi = 1000m;
        int months = 12;
        var (gross, net, taxRate) = CdbCalculator.Calculate(vi, months);
        decimal profit = gross - vi;
        decimal tax = profit * taxRate;
        Assert.True(tax >= 0);
        Assert.True(net <= gross);
        Assert.True(net >= vi);
        Assert.True(Math.Abs(net - (gross - tax)) <= 0.01m);
    }

    [Fact]
    public void Calculate_Regression_ChangingMonthsDoesNotCarryPreviousResult()
    {
        decimal vi = 1000m;
        var (_, net6, _) = CdbCalculator.Calculate(vi, 6);
        var (_, net12, _) = CdbCalculator.Calculate(vi, 12);

        var (_, net12Isolated, _) = CdbCalculator.Calculate(vi, 12);
        Assert.Equal(net12Isolated, net12);
        Assert.NotEqual(net6, net12);
    }

    [Fact]
    public void Calculate_Rounding_OnlyOutputRoundedToTwoDecimals()
    {
        decimal vi = 1234.56m;
        var (gross, net, _) = CdbCalculator.Calculate(vi, 12);
        decimal grossFrac = gross - Math.Floor(gross);
        decimal netFrac = net - Math.Floor(net);
        Assert.True(grossFrac == 0 || (grossFrac * 100 - Math.Floor(grossFrac * 100)) == 0);
        Assert.True(netFrac == 0 || (netFrac * 100 - Math.Floor(netFrac * 100)) == 0);
    }

    [Fact]
    public void Calculate_ZeroProfit_NegativeOrZeroInitialValueStillComputes()
    {
        var (gross0, net0, tr0) = CdbCalculator.Calculate(0m, 12);
        Assert.Equal(0m, gross0);
        Assert.Equal(0m, net0);
    }
}
