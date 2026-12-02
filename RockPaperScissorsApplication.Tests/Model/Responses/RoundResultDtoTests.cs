using System.Text.Json;
using System.Text.Json.Serialization;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Responses;

namespace RockPaperScissorsApplication.Tests.Model.Responses;

public class RoundResultDtoTests
{
    [Fact]
    public void NewInstance_HasDefaultValues()
    {
        var dto = new RoundResultDto();

        Assert.Equal(Move.Rock, dto.PlayerMove);
        Assert.Equal(Move.Rock, dto.ComputerMove);
        Assert.Equal(WinningResult.Win, dto.WinningResult);
    }

    [Fact]
    public void Properties_RoundTripAssignedValues()
    {
        var dto = new RoundResultDto
        {
            PlayerMove = Move.Paper,
            ComputerMove = Move.Scissors,
            WinningResult = WinningResult.Loss
        };

        Assert.Equal(Move.Paper, dto.PlayerMove);
        Assert.Equal(Move.Scissors, dto.ComputerMove);
        Assert.Equal(WinningResult.Loss, dto.WinningResult);
    }

    [Fact]
    public void Serialize_WritesEnumsAsNamesForTheFrontend()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        var dto = new RoundResultDto
        {
            PlayerMove = Move.Paper,
            ComputerMove = Move.Rock,
            WinningResult = WinningResult.Win
        };

        var json = JsonSerializer.Serialize(dto, options);

        Assert.Equal("{\"playerMove\":\"Paper\",\"computerMove\":\"Rock\",\"winningResult\":\"Win\"}", json);
    }
}
