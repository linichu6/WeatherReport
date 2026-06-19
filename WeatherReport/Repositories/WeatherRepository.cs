using System.Net;
using System.Text.Json;
using WeatherReport.Contracts;


namespace WeatherReport.Repositories
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly HttpClient _httpClient;

        public WeatherRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IpLocationResponse?> GetLocationByIpAsync(string ip)
        {
            var response =
                await _httpClient.GetStringAsync(
                    $"http://ip-api.com/json/{ip}");

            return JsonSerializer.Deserialize<IpLocationResponse>(
                response,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }

        public async Task<GeoResult?> GetLocationByZipAsync(string zipCode)
        {
            var response =
                await _httpClient.GetStringAsync(
                    $"https://geocoding-api.open-meteo.com/v1/search?name={zipCode}&count=1");

            var geoResponse =
                JsonSerializer.Deserialize<GeoResponse>(
                    response,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return geoResponse?.Results?.FirstOrDefault();
        }

        public async Task<object?> GetCurrentWeatherAsync(
            double latitude,
            double longitude)
        {
            var response =
                await _httpClient.GetStringAsync(
                    $"https://api.open-meteo.com/v1/forecast" +
                    $"?latitude={latitude}" +
                    $"&longitude={longitude}" +
                    $"&current_weather=true");

            return JsonSerializer.Deserialize<object>(response);
        }
    }
}
