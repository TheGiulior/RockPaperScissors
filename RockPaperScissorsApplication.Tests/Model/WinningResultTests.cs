using RockPaperScissorsApplication.Model;

namespace RockPaperScissorsApplication.Tests.Model;

public class WinningResultTests
{
    // These values are persisted as integers in the database.
    [Theory]
    [InlineData(WinningResult.Win, 0)]
    [InlineData(WinningResult.Loss, 1)]
    [InlineData(WinningResult.Draw, 2)]
    public void WinningResult_HasExpectedUnderlyingValue(WinningResult result, int expected)
    {
        Assert.Equal(expected, (int)result);
    }

    [Fact]
    public void WinningResult_DefinesExactlyThreeOutcomes()
    {
        Assert.Equal(
            new[] { WinningResult.Win, WinningResult.Loss, WinningResult.Draw },
            Enum.GetValues<WinningResult>());
    }
}
