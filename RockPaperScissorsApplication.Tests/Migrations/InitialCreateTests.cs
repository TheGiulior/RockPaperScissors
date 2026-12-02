using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RockPaperScissorsApplication.Migrations;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Repositories;

namespace RockPaperScissorsApplication.Tests.Migrations;

public sealed class InitialCreateTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<GameDbContext> _options;

    public InitialCreateTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<GameDbContext>().UseSqlite(_connection).Options;
    }

    public void Dispose() => _connection.Dispose();

    [Fact]
    public async Task Up_CreatesRoundResultsTableThatAcceptsRows()
    {
        await using var context = new GameDbContext(_options);

        await context.Database.MigrateAsync();

        var applied = await context.Database.GetAppliedMigrationsAsync();
        Assert.Contains(applied, id => id.EndsWith("_InitialCreate", StringComparison.Ordinal));

        context.RoundResults.Add(new RoundResult
        {
            Id = Guid.NewGuid(),
            PlayerMove = Move.Rock,
            ComputerMove = Move.Paper,
            WinningResult = WinningResult.Loss,
            TimePlayed = DateTime.Now
        });
        await context.SaveChangesAsync();
        Assert.Equal(1, await context.RoundResults.CountAsync());
    }

    [Fact]
    public async Task Down_DropsRoundResultsTable()
    {
        await using var context = new GameDbContext(_options);
        await context.Database.MigrateAsync();

        context.Database.GetService<IMigrator>().Migrate("0");

        Assert.Empty(await context.Database.GetAppliedMigrationsAsync());
        Assert.Throws<SqliteException>(() => context.RoundResults.Count());
    }

    [Fact]
    public void TargetModel_DescribesRoundResultEntity()
    {
        var migration = new InitialCreate();

        var entity = migration.TargetModel.FindEntityType(typeof(RoundResult).FullName!);

        Assert.NotNull(entity);
        Assert.NotNull(entity!.FindProperty(nameof(RoundResult.Id)));
        Assert.NotNull(entity.FindProperty(nameof(RoundResult.PlayerMove)));
        Assert.NotNull(entity.FindProperty(nameof(RoundResult.ComputerMove)));
        Assert.NotNull(entity.FindProperty(nameof(RoundResult.WinningResult)));
        Assert.NotNull(entity.FindProperty(nameof(RoundResult.TimePlayed)));
    }

    [Fact]
    public void ModelSnapshot_MatchesTheCurrentModel()
    {
        using var context = new GameDbContext(_options);

        var snapshot = context.Database.GetService<IMigrationsAssembly>().ModelSnapshot;

        Assert.NotNull(snapshot);
        var entity = snapshot!.Model.FindEntityType(typeof(RoundResult).FullName!);
        Assert.NotNull(entity);
        Assert.Equal("RoundResults", entity!.GetTableName());
    }
}
