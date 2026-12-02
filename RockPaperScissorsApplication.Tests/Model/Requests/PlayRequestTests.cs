using System.Text.Json;
using System.Text.Json.Serialization;
using RockPaperScissorsApplication.Model;
using RockPaperScissorsApplication.Model.Requests;

namespace RockPaperScissorsApplication.Tests.Model.Requests;

public class PlayRequestTests
{
    private static JsonSerializerOptions ApiJsonOptions()
    {
        // Mirrors the web defaults plus the enum converter configured in Program.cs.
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }

    [Fact]
    public void NewInstance_DefaultsToRock()
    {
        Assert.Equal(Move.Rock, new PlayRequest().PlayerMove);
    }

    [Fact]
    public void PlayerMove_RoundTripsAssignedValue()
    {
        var request = new PlayRequest { PlayerMove = Move.Scissors };

        Assert.Equal(Move.Scissors, request.PlayerMove);
    }

    [Theory]
    [InlineData("Rock", Move.Rock)]
    [InlineData("Paper", Move.Paper)]
    [InlineData("Scissors", Move.Scissors)]
    public void Deserialize_AcceptsMoveNamesSentByTheFrontend(string name, Move expected)
    {
        var json = $"{{\"playerMove\":\"{name}\"}}";

        var request = JsonSerializer.Deserialize<PlayRequest>(json, ApiJsonOptions());

        Assert.NotNull(request);
        Assert.Equal(expected, request!.PlayerMove);
    }

    [Fact]
    public void Deserialize_RejectsUnknownMoveName()
    {
        const string json = "{\"playerMove\":\"Lizard\"}";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<PlayRequest>(json, ApiJsonOptions()));
    }
}
