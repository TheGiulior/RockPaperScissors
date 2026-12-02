namespace RockPaperScissorsApplication.Tests;

public class WeatherForecastTests
{
    [Fact]
    public void NewInstance_HasDefaultValues()
    {
        var forecast = new WeatherForecast();

        Assert.Equal(default, forecast.Date);
        Assert.Equal(0, forecast.TemperatureC);
        Assert.Null(forecast.Summary);
    }

    [Fact]
    public void Properties_RoundTripAssignedValues()
    {
        var date = new DateOnly(2026, 12, 2);

        var forecast = new WeatherForecast
        {
            Date = date,
            TemperatureC = 7,
            Summary = "Chilly"
        };

        Assert.Equal(date, forecast.Date);
        Assert.Equal(7, forecast.TemperatureC);
        Assert.Equal("Chilly", forecast.Summary);
    }

    [Theory]
    [InlineData(0, 32)]
    [InlineData(1, 33)]
    [InlineData(100, 211)]
    [InlineData(-10, 15)]
    public void TemperatureF_IsDerivedFromTemperatureC(int celsius, int expectedFahrenheit)
    {
        var forecast = new WeatherForecast { TemperatureC = celsius };

        Assert.Equal(expectedFahrenheit, forecast.TemperatureF);
    }
}
