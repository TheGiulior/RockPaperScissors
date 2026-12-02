using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RockPaperScissorsApplication.Interfaces;
using RockPaperScissorsApplication.Repositories;
using RockPaperScissorsApplication.Services;

namespace RockPaperScissorsApplication.Tests;

public class BootstrapTests
{
    private static HostApplicationBuilder CreateConfiguredBuilder()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.AddRockPaperScissors();
        return builder;
    }

    [Fact]
    public void AddRockPaperScissors_RegistersGameServiceAsTransient()
    {
        var builder = CreateConfiguredBuilder();

        var descriptor = Assert.Single(builder.Services, d => d.ServiceType == typeof(IGameService));

        Assert.Equal(typeof(GameService), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, descriptor.Lifetime);
    }

    [Fact]
    public void AddRockPaperScissors_RegistersRoundRepositoryAsTransient()
    {
        var builder = CreateConfiguredBuilder();

        var descriptor = Assert.Single(builder.Services, d => d.ServiceType == typeof(IRoundRepository));

        Assert.Equal(typeof(RoundRepository), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, descriptor.Lifetime);
    }

    [Fact]
    public void AddRockPaperScissors_RegistersGameDbContext()
    {
        var builder = CreateConfiguredBuilder();

        Assert.Contains(builder.Services, d => d.ServiceType == typeof(GameDbContext));
    }

    [Fact]
    public void AddRockPaperScissors_ConfiguresDbContextForSqliteGameDatabase()
    {
        var builder = CreateConfiguredBuilder();
        using var provider = builder.Services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<GameDbContext>();

        Assert.Equal("Microsoft.EntityFrameworkCore.Sqlite", context.Database.ProviderName);
        Assert.Equal("Data Source=game.db", context.Database.GetConnectionString());
    }

    [Fact]
    public void AddRockPaperScissors_AllowsResolvingTheWholeObjectGraph()
    {
        var builder = CreateConfiguredBuilder();
        using var provider = builder.Services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var service = scope.ServiceProvider.GetRequiredService<IGameService>();
        var repository = scope.ServiceProvider.GetRequiredService<IRoundRepository>();

        Assert.IsType<GameService>(service);
        Assert.IsType<RoundRepository>(repository);
    }
}
