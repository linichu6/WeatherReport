using WeatherReport.Contracts;

namespace WeatherReport.Repositories;
public interface IWeatherRepository
{
    Task<IpLocationResponse?> GetLocationByIpAsync(string ip);

    Task<GeoResult?> GetLocationByZipAsync(string zipCode);

    Task<object?> GetCurrentWeatherAsync(
        double latitude,
        double longitude);
}
