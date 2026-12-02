using RockPaperScissorsApplication.Model;

namespace RockPaperScissorsApplication.Tests.Model;

public class RoundResultTests
{
    [Fact]
    public void NewInstance_HasDefaultValues()
    {
        var round = new RoundResult();

        Assert.Equal(Guid.Empty, round.Id);
        Assert.Equal(Move.Rock, round.PlayerMove);
        Assert.Equal(Move.Rock, round.ComputerMove);
        Assert.Equal(WinningResult.Win, round.WinningResult);
        Assert.Equal(default, round.TimePlayed);
    }

    [Fact]
    public void Properties_RoundTripAssignedValues()
    {
        var id = Guid.NewGuid();
        var played = new DateTime(2026, 12, 2, 12, 0, 0);

        var round = new RoundResult
        {
            Id = id,
            PlayerMove = Move.Scissors,
            ComputerMove = Move.Paper,
            WinningResult = WinningResult.Win,
            TimePlayed = played
        };

        Assert.Equal(id, round.Id);
        Assert.Equal(Move.Scissors, round.PlayerMove);
        Assert.Equal(Move.Paper, round.ComputerMove);
        Assert.Equal(WinningResult.Win, round.WinningResult);
        Assert.Equal(played, round.TimePlayed);
    }
}
