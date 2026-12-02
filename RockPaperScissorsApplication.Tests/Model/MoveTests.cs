using RockPaperScissorsApplication.Model;

namespace RockPaperScissorsApplication.Tests.Model;

public class MoveTests
{
    // GameService casts Random.Next(0, 3) to Move, so these values are load-bearing.
    [Theory]
    [InlineData(Move.Rock, 0)]
    [InlineData(Move.Paper, 1)]
    [InlineData(Move.Scissors, 2)]
    public void Move_HasExpectedUnderlyingValue(Move move, int expected)
    {
        Assert.Equal(expected, (int)move);
    }

    [Fact]
    public void Move_DefinesExactlyThreeMoves()
    {
        Assert.Equal(
            new[] { Move.Rock, Move.Paper, Move.Scissors },
            Enum.GetValues<Move>());
    }

    [Fact]
    public void Move_DefaultIsRock()
    {
        Assert.Equal(Move.Rock, default(Move));
    }
}
