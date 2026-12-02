using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Repositories;

namespace RockPaperScissorsApplication.Tests.Repositories;

public sealed class GameDbContextTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<GameDbContext> _options;

    public GameDbContextTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<GameDbContext>().UseSqlite(_connection).Options;
    }

    public void Dispose() => _connection.Dispose();

    [Fact]
    public void RoundResults_IsAvailableOnContext()
    {
        using var context = new GameDbContext(_options);

        Assert.NotNull(context.RoundResults);
    }

    [Fact]
    public void Model_MapsRoundResultToRoundResultsTableWithIdKey()
    {
        using var context = new GameDbContext(_options);

        var entity = context.Model.FindEntityType(typeof(RoundResult));

        Assert.NotNull(entity);
        Assert.Equal("RoundResults", entity!.GetTableName());
        Assert.Equal("Id", Assert.Single(entity.FindPrimaryKey()!.Properties).Name);
    }

    [Fact]
    public async Task EnsureCreated_AllowsRoundTrippingARoundResult()
    {
        var id = Guid.NewGuid();
        var played = new DateTime(2026, 12, 2, 9, 30, 0);
        await using (var context = new GameDbContext(_options))
        {
            await context.Database.EnsureCreatedAsync();
            context.RoundResults.Add(new RoundResult
            {
                Id = id,
                PlayerMove = Move.Scissors,
                ComputerMove = Move.Paper,
                WinningResult = WinningResult.Win,
                TimePlayed = played
            });
            await context.SaveChangesAsync();
        }

        await using var verify = new GameDbContext(_options);
        var loaded = await verify.RoundResults.SingleAsync(r => r.Id == id);
        Assert.Equal(Move.Scissors, loaded.PlayerMove);
        Assert.Equal(Move.Paper, loaded.ComputerMove);
        Assert.Equal(WinningResult.Win, loaded.WinningResult);
        Assert.Equal(played, loaded.TimePlayed);
    }
}
