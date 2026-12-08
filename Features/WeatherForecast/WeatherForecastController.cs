using Api.Features.WeatherForecast.DTOs;
using Microsoft.AspNetCore.Mvc;
namespace Api.Features.WeatherForecast;
[ApiController]
[Route("api/[controller]")]

public class WeatherForecastController : ControllerBase
{
    private static string SummaryFor(int temperatureC) => temperatureC switch
    {
        < 0 => "Freezing",
        < 5 => "Bracing",
        < 10 => "Chilly",
        < 15 => "Cool",
        < 20 => "Mild",
        < 25 => "Warm",
        < 30 => "Balmy",
        < 35 => "Hot",
        < 45 => "Sweltering",
        _ => "Scorching"
    };

    [HttpGet]
    public ActionResult<IEnumerable<WeatherForecastResponse>> Index()
    {
        var forecast =  Enumerable.Range(1, 5).Select(value =>
        {
            var temperatureC = Random.Shared.Next(-20, 55);
            return new WeatherForecastResponse
            (
                DateOnly.FromDateTime(DateTime.Now.AddDays(value)),
                temperatureC,
                SummaryFor(temperatureC)
            );
        })
        .ToArray();
        return Ok(new { message = "Forecast retrieved successfully", data = forecast });
    }
}