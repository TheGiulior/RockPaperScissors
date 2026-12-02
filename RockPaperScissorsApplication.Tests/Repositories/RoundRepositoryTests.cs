using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RockPaperScissorsApplication.Interfaces;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Responses;
using RockPaperScissorsApplication.Repositories;

namespace RockPaperScissorsApplication.Tests.Repositories;

public sealed class RoundRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<GameDbContext> _options;

    public RoundRepositoryTests()
    {
        // An in-memory SQLite database lives as long as its connection stays open.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<GameDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new GameDbContext(_options);
        context.Database.EnsureCreated();
    }

    public void Dispose() => _connection.Dispose();

    private GameDbContext NewContext() => new(_options);

    [Fact]
    public async Task SaveRoundResultAsync_PersistsAllMappedFields()
    {
        var dto = new RoundResultDto
        {
            PlayerMove = Move.Paper,
            ComputerMove = Move.Scissors,
            WinningResult = WinningResult.Loss
        };
        await using (var context = NewContext())
        {
            await new RoundRepository(context).SaveRoundResultAsync(dto);
        }

        await using var verify = NewContext();
        var saved = await verify.RoundResults.SingleAsync();
        Assert.Equal(Move.Paper, saved.PlayerMove);
        Assert.Equal(Move.Scissors, saved.ComputerMove);
        Assert.Equal(WinningResult.Loss, saved.WinningResult);
    }

    [Fact]
    public async Task SaveRoundResultAsync_AssignsNewIdAndTimestamp()
    {
        var before = DateTime.Now;
        await using (var context = NewContext())
        {
            await new RoundRepository(context).SaveRoundResultAsync(new RoundResultDto());
        }
        var after = DateTime.Now;

        await using var verify = NewContext();
        var saved = await verify.RoundResults.SingleAsync();
        Assert.NotEqual(Guid.Empty, saved.Id);
        Assert.InRange(saved.TimePlayed, before, after);
    }

    [Fact]
    public async Task SaveRoundResultAsync_GivesEachRoundADistinctId()
    {
        await using (var context = NewContext())
        {
            var repository = new RoundRepository(context);
            await repository.SaveRoundResultAsync(new RoundResultDto());
            await repository.SaveRoundResultAsync(new RoundResultDto());
        }

        await using var verify = NewContext();
        var ids = await verify.RoundResults.Select(r => r.Id).ToListAsync();
        Assert.Equal(2, ids.Distinct().Count());
    }

    [Fact]
    public async Task GetAllRounds_WhenEmpty_ReturnsEmptyList()
    {
        await using var context = NewContext();

        var rounds = await new RoundRepository(context).GetAllRounds();

        Assert.Empty(rounds);
    }

    [Fact]
    public async Task GetAllRounds_ReturnsEveryRoundNewestFirst()
    {
        var oldest = new RoundResult { Id = Guid.NewGuid(), TimePlayed = new DateTime(2026, 1, 1, 10, 0, 0), PlayerMove = Move.Rock, ComputerMove = Move.Rock, WinningResult = WinningResult.Draw };
        var newest = new RoundResult { Id = Guid.NewGuid(), TimePlayed = new DateTime(2026, 3, 1, 10, 0, 0), PlayerMove = Move.Paper, ComputerMove = Move.Rock, WinningResult = WinningResult.Win };
        var middle = new RoundResult { Id = Guid.NewGuid(), TimePlayed = new DateTime(2026, 2, 1, 10, 0, 0), PlayerMove = Move.Scissors, ComputerMove = Move.Rock, WinningResult = WinningResult.Loss };
        await using (var seed = NewContext())
        {
            // Inserted out of order on purpose.
            seed.RoundResults.AddRange(middle, oldest, newest);
            await seed.SaveChangesAsync();
        }

        await using var context = NewContext();
        var rounds = await new RoundRepository(context).GetAllRounds();

        Assert.Equal(new[] { newest.Id, middle.Id, oldest.Id }, rounds.Select(r => r.Id));
    }

    [Fact]
    public async Task SavedRounds_AreReturnedByGetAllRounds()
    {
        await using (var context = NewContext())
        {
            await new RoundRepository(context).SaveRoundResultAsync(new RoundResultDto
            {
                PlayerMove = Move.Rock,
                ComputerMove = Move.Scissors,
                WinningResult = WinningResult.Win
            });
        }

        await using var verify = NewContext();
        var rounds = await new RoundRepository(verify).GetAllRounds();

        var round = Assert.Single(rounds);
        Assert.Equal(Move.Rock, round.PlayerMove);
        Assert.Equal(Move.Scissors, round.ComputerMove);
        Assert.Equal(WinningResult.Win, round.WinningResult);
    }

    [Fact]
    public void RoundRepository_ImplementsIRoundRepository()
    {
        using var context = NewContext();

        IRoundRepository repository = new RoundRepository(context);

        Assert.NotNull(repository);
    }
}
