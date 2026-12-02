using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using RockPaperScissorsApplication.Controllers;
using RockPaperScissorsApplication.Interfaces;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Requests;
using RockPaperScissorsApplication.Model.Responses;

namespace RockPaperScissorsApplication.Tests.Controllers;

public class GameControllerTests
{
    private sealed class FakeGameService : IGameService
    {
        public List<Move> PlayedMoves { get; } = new();
        public int HistoryCalls { get; private set; }
        public RoundResultDto PlayResult { get; set; } = new();
        public List<RoundResult> History { get; set; } = new();
        public Exception? Failure { get; set; }

        public Task<RoundResultDto> PlayRound(Move playerMove)
        {
            PlayedMoves.Add(playerMove);
            return Failure is null
                ? Task.FromResult(PlayResult)
                : Task.FromException<RoundResultDto>(Failure);
        }

        public Task<List<RoundResult>> GetRoundHistory()
        {
            HistoryCalls++;
            return Failure is null
                ? Task.FromResult(History)
                : Task.FromException<List<RoundResult>>(Failure);
        }
    }

    [Theory]
    [InlineData(Move.Rock)]
    [InlineData(Move.Paper)]
    [InlineData(Move.Scissors)]
    public async Task Play_ForwardsPlayerMoveToService(Move move)
    {
        var service = new FakeGameService();
        var controller = new GameController(service);

        await controller.Play(new PlayRequest { PlayerMove = move });

        Assert.Equal(new[] { move }, service.PlayedMoves);
    }

    [Fact]
    public async Task Play_ReturnsOkWithServiceResult()
    {
        var expected = new RoundResultDto
        {
            PlayerMove = Move.Paper,
            ComputerMove = Move.Rock,
            WinningResult = WinningResult.Win
        };
        var controller = new GameController(new FakeGameService { PlayResult = expected });

        var actionResult = await controller.Play(new PlayRequest { PlayerMove = Move.Paper });

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        Assert.Equal(200, ok.StatusCode);
        Assert.Same(expected, ok.Value);
    }

    [Fact]
    public async Task Play_PropagatesServiceException()
    {
        var controller = new GameController(new FakeGameService { Failure = new InvalidOperationException("boom") });

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => controller.Play(new PlayRequest { PlayerMove = Move.Rock }));

        Assert.Equal("boom", ex.Message);
    }

    [Fact]
    public async Task GetRoundHistory_ReturnsOkWithServiceHistory()
    {
        var history = new List<RoundResult>
        {
            new() { Id = Guid.NewGuid(), PlayerMove = Move.Rock, ComputerMove = Move.Scissors, WinningResult = WinningResult.Win },
            new() { Id = Guid.NewGuid(), PlayerMove = Move.Paper, ComputerMove = Move.Paper, WinningResult = WinningResult.Draw }
        };
        var service = new FakeGameService { History = history };
        var controller = new GameController(service);

        var actionResult = await controller.GetRoundHistory();

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        Assert.Equal(200, ok.StatusCode);
        Assert.Same(history, ok.Value);
        Assert.Equal(1, service.HistoryCalls);
    }

    [Fact]
    public async Task GetRoundHistory_WhenNoRounds_ReturnsOkWithEmptyList()
    {
        var controller = new GameController(new FakeGameService());

        var actionResult = await controller.GetRoundHistory();

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        var value = Assert.IsType<List<RoundResult>>(ok.Value);
        Assert.Empty(value);
    }

    [Fact]
    public async Task GetRoundHistory_PropagatesServiceException()
    {
        var controller = new GameController(new FakeGameService { Failure = new InvalidOperationException("db down") });

        await Assert.ThrowsAsync<InvalidOperationException>(() => controller.GetRoundHistory());
    }

    [Fact]
    public void Controller_IsApiControllerRoutedUnderApiController()
    {
        var type = typeof(GameController);

        Assert.NotNull(type.GetCustomAttribute<ApiControllerAttribute>());
        Assert.Equal("api/[controller]", type.GetCustomAttribute<RouteAttribute>()!.Template);
        Assert.True(typeof(ControllerBase).IsAssignableFrom(type));
    }

    [Fact]
    public void Play_IsMappedToPostPlay()
    {
        var method = typeof(GameController).GetMethod(nameof(GameController.Play))!;

        var attribute = method.GetCustomAttribute<HttpPostAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("play", attribute!.Template);
    }

    [Fact]
    public void GetRoundHistory_IsMappedToGetOnControllerRoot()
    {
        var method = typeof(GameController).GetMethod(nameof(GameController.GetRoundHistory))!;

        var attribute = method.GetCustomAttribute<HttpGetAttribute>();

        Assert.NotNull(attribute);
        Assert.Null(attribute!.Template);
    }
}
