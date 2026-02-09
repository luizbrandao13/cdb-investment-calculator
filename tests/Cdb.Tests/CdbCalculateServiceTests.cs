using Cdb.Application;
using Xunit;

namespace Cdb.Tests;

public class CdbCalculateServiceTests
{
    private readonly CdbCalculateService _service = new();

    [Fact]
    public void Calculate_ValidRequest_ReturnsSuccessWithResult()
    {
        var request = new CdbCalculateRequest { InitialValue = 1000m, Months = 12 };
        var response = _service.Calculate(request);
        Assert.True(response.Success);
        Assert.NotNull(response.Result);
        Assert.True(response.Result!.GrossValue > 1000m);
        Assert.True(response.Result.NetValue > 1000m);
        Assert.Equal(0.20m, response.Result.TaxRate);
    }

    [Fact]
    public void Calculate_InitialValueZero_ReturnsInvalidInput()
    {
        var request = new CdbCalculateRequest { InitialValue = 0m, Months = 12 };
        var response = _service.Calculate(request);
        Assert.False(response.Success);
        Assert.Equal(CommandResultStatus.InvalidInput, response.Status);
        Assert.Single(response.Errors);
        Assert.Equal("INVALID_INITIAL_VALUE", response.Errors[0].Key);
    }

    [Fact]
    public void Calculate_InitialValueNegative_ReturnsInvalidInput()
    {
        var request = new CdbCalculateRequest { InitialValue = -100m, Months = 12 };
        var response = _service.Calculate(request);
        Assert.False(response.Success);
        Assert.Equal(CommandResultStatus.InvalidInput, response.Status);
    }

    [Fact]
    public void Calculate_MonthsOne_ReturnsInvalidInput()
    {
        var request = new CdbCalculateRequest { InitialValue = 1000m, Months = 1 };
        var response = _service.Calculate(request);
        Assert.False(response.Success);
        Assert.Single(response.Errors);
        Assert.Equal("INVALID_MONTHS", response.Errors[0].Key);
    }

    [Fact]
    public void Calculate_MonthsExceeds600_ReturnsInvalidInput()
    {
        var request = new CdbCalculateRequest { InitialValue = 1000m, Months = 601 };
        var response = _service.Calculate(request);
        Assert.False(response.Success);
        Assert.Equal("MONTHS_EXCEEDS_MAXIMUM", response.Errors[0].Key);
    }

    [Fact]
    public void Calculate_Months600_ReturnsSuccess()
    {
        var request = new CdbCalculateRequest { InitialValue = 1000m, Months = 600 };
        var response = _service.Calculate(request);
        Assert.True(response.Success);
        Assert.NotNull(response.Result);
    }

    [Fact]
    public void Calculate_MonthsTwo_ReturnsSuccess()
    {
        var request = new CdbCalculateRequest { InitialValue = 500m, Months = 2 };
        var response = _service.Calculate(request);
        Assert.True(response.Success);
        Assert.NotNull(response.Result);
        Assert.True(response.Result!.GrossValue > 500m);
    }
}
