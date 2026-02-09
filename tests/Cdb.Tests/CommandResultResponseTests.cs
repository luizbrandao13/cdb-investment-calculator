using Cdb.Application;
using Xunit;

namespace Cdb.Tests;

public class CommandResultResponseTests
{
    [Fact]
    public void Constructor_Success_InitializesCorrectly()
    {
        var result = new CdbCalculateResult { GrossValue = 100m, NetValue = 95m, TaxRate = 0.20m };
        var response = new CommandResultResponse<CdbCalculateResult>(result);
        Assert.True(response.Success);
        Assert.NotNull(response.Result);
        Assert.Equal(100m, response.Result!.GrossValue);
        Assert.Empty(response.Errors);
        Assert.Equal(CommandResultStatus.Ok, response.Status);
    }

    [Fact]
    public void Constructor_Error_InitializesCorrectly()
    {
        var response = new CommandResultResponse<CdbCalculateResult>(
            new Cdb.Domain.BadRequestError("K", "M"),
            CommandResultStatus.InvalidInput);
        Assert.False(response.Success);
        Assert.Single(response.Errors);
        Assert.Equal("K", response.Errors[0].Key);
        Assert.Null(response.Result);
    }
}
