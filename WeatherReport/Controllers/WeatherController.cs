using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using WeatherReport.Providers;

namespace WeatherApi.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherProvider _provider;

    public WeatherController(IWeatherProvider provider)
    {
        _provider = provider;
    }

    [HttpGet("current-location")]
    public async Task<IActionResult> GetCurrentLocationWeather()
    {
        var ip =
            HttpContext.Connection.RemoteIpAddress?.ToString();

        if (string.IsNullOrWhiteSpace(ip))
        {
            return BadRequest("Unable to determine IP.");
        }

        if (HttpContext.Connection.RemoteIpAddress?.ToString() == "::1")
        {
            var zipResult =
                await _provider.GetWeatherByZipCodeAsync("10001");

            return Ok(zipResult);
        }

        var locationResult =
            await _provider.GetCurrentLocationWeatherAsync(ip);

        return Ok(locationResult);
    }

    [HttpGet("by-zip/{zipCode}")]
    public async Task<IActionResult> GetWeatherByZipCode(
        string zipCode)
    {
        if (string.IsNullOrWhiteSpace(zipCode))
        {
            return BadRequest("Zip code is required.");
        }

        var zipPattern = @"^\d{5}(-\d{4})?$";
        if (!System.Text.RegularExpressions.Regex.IsMatch(zipCode, zipPattern))
        {
            return BadRequest("Invalid zip code.");
        }

        var result =
            await _provider.GetWeatherByZipCodeAsync(zipCode);

        return Ok(result);
    }
}