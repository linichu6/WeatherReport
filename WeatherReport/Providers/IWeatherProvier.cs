using WeatherReport.Contracts;
namespace WeatherReport.Providers;

public interface IWeatherProvider
{
    Task<WeatherResponse> GetCurrentLocationWeatherAsync(string ip);

    Task<WeatherResponse> GetWeatherByZipCodeAsync(string zipCode);
}
