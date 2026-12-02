using RockPaperScissorsApplication.Interfaces;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Responses;
using RockPaperScissorsApplication.Services;

namespace RockPaperScissorsApplication.Tests.Services;

public class GameServiceTests
{
    private const int Iterations = 500;

    private sealed class FakeRoundRepository : IRoundRepository
    {
        public List<RoundResultDto> Saved { get; } = new();
        public List<RoundResult> Rounds { get; set; } = new();
        public Exception? SaveFailure { get; set; }
        public Exception? ReadFailure { get; set; }

        public Task SaveRoundResultAsync(RoundResultDto roundResult)
        {
            if (SaveFailure is not null) return Task.FromException(SaveFailure);
            Saved.Add(roundResult);
            return Task.CompletedTask;
        }

        public Task<List<RoundResult>> GetAllRounds() =>
            ReadFailure is null
                ? Task.FromResult(Rounds)
                : Task.FromException<List<RoundResult>>(ReadFailure);
    }

    // Independent oracle of the game rules: (player, computer) -> outcome for the player.
    private static readonly Dictionary<(Move Player, Move Computer), WinningResult> Rules = new()
    {
        [(Move.Rock, Move.Rock)] = WinningResult.Draw,
        [(Move.Rock, Move.Paper)] = WinningResult.Loss,
        [(Move.Rock, Move.Scissors)] = WinningResult.Win,
        [(Move.Paper, Move.Rock)] = WinningResult.Win,
        [(Move.Paper, Move.Paper)] = WinningResult.Draw,
        [(Move.Paper, Move.Scissors)] = WinningResult.Loss,
        [(Move.Scissors, Move.Rock)] = WinningResult.Loss,
        [(Move.Scissors, Move.Paper)] = WinningResult.Win,
        [(Move.Scissors, Move.Scissors)] = WinningResult.Draw
    };

    public static TheoryData<Move> AllMoves => new() { Move.Rock, Move.Paper, Move.Scissors };

    [Theory]
    [MemberData(nameof(AllMoves))]
    public async Task PlayRound_ReturnsPlayersOwnMove(Move playerMove)
    {
        var service = new GameService(new FakeRoundRepository());

        var result = await service.PlayRound(playerMove);

        Assert.Equal(playerMove, result.PlayerMove);
    }

    [Theory]
    [MemberData(nameof(AllMoves))]
    public async Task PlayRound_AlwaysReturnsValidComputerMove(Move playerMove)
    {
        var service = new GameService(new FakeRoundRepository());

        for (var i = 0; i < Iterations; i++)
        {
            var result = await service.PlayRound(playerMove);

            Assert.True(Enum.IsDefined(result.ComputerMove));
        }
    }

    [Theory]
    [MemberData(nameof(AllMoves))]
    public async Task PlayRound_OutcomeFollowsRockPaperScissorsRules(Move playerMove)
    {
        var service = new GameService(new FakeRoundRepository());

        for (var i = 0; i < Iterations; i++)
        {
            var result = await service.PlayRound(playerMove);

            Assert.Equal(Rules[(result.PlayerMove, result.ComputerMove)], result.WinningResult);
        }
    }

    [Theory]
    [MemberData(nameof(AllMoves))]
    public async Task PlayRound_EventuallyProducesEveryComputerMoveAndOutcome(Move playerMove)
    {
        var service = new GameService(new FakeRoundRepository());
        var computerMoves = new HashSet<Move>();
        var outcomes = new HashSet<WinningResult>();

        // 1000 rounds: the chance of missing any one of three equally likely moves is (2/3)^1000.
        for (var i = 0; i < 2 * Iterations; i++)
        {
            var result = await service.PlayRound(playerMove);
            computerMoves.Add(result.ComputerMove);
            outcomes.Add(result.WinningResult);
        }

        Assert.Equal(3, computerMoves.Count);
        Assert.Equal(3, outcomes.Count);
    }

    [Fact]
    public async Task PlayRound_SavesTheReturnedResultExactlyOnce()
    {
        var repository = new FakeRoundRepository();
        var service = new GameService(repository);

        var result = await service.PlayRound(Move.Rock);

        var saved = Assert.Single(repository.Saved);
        Assert.Same(result, saved);
    }

    [Fact]
    public async Task PlayRound_SavesEveryRoundPlayed()
    {
        var repository = new FakeRoundRepository();
        var service = new GameService(repository);

        await service.PlayRound(Move.Rock);
        await service.PlayRound(Move.Paper);
        await service.PlayRound(Move.Scissors);

        Assert.Equal(
            new[] { Move.Rock, Move.Paper, Move.Scissors },
            repository.Saved.Select(r => r.PlayerMove));
    }

    [Fact]
    public async Task PlayRound_WhenSavingFails_PropagatesTheException()
    {
        var repository = new FakeRoundRepository { SaveFailure = new InvalidOperationException("cannot save") };
        var service = new GameService(repository);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.PlayRound(Move.Paper));

        Assert.Equal("cannot save", ex.Message);
    }

    [Fact]
    public async Task GetRoundHistory_ReturnsRoundsFromRepository()
    {
        var rounds = new List<RoundResult>
        {
            new() { Id = Guid.NewGuid(), PlayerMove = Move.Rock, ComputerMove = Move.Paper, WinningResult = WinningResult.Loss },
            new() { Id = Guid.NewGuid(), PlayerMove = Move.Scissors, ComputerMove = Move.Paper, WinningResult = WinningResult.Win }
        };
        var service = new GameService(new FakeRoundRepository { Rounds = rounds });

        var history = await service.GetRoundHistory();

        Assert.Same(rounds, history);
    }

    [Fact]
    public async Task GetRoundHistory_WhenNoRounds_ReturnsEmptyList()
    {
        var service = new GameService(new FakeRoundRepository());

        var history = await service.GetRoundHistory();

        Assert.Empty(history);
    }

    [Fact]
    public async Task GetRoundHistory_WhenRepositoryFails_PropagatesTheException()
    {
        var repository = new FakeRoundRepository { ReadFailure = new InvalidOperationException("cannot read") };
        var service = new GameService(repository);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetRoundHistory());
    }

    [Fact]
    public void GameService_ImplementsIGameService()
    {
        IGameService service = new GameService(new FakeRoundRepository());

        Assert.NotNull(service);
    }
}
