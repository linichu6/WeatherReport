using WeatherReport.Contracts;
using WeatherReport.Repositories;

namespace WeatherReport.Providers
{
    public class WeatherProvider : IWeatherProvider
    {
        private readonly IWeatherRepository _repository;

        public WeatherProvider(IWeatherRepository repository)
        {
            _repository = repository;
        }

        public async Task<WeatherResponse> GetCurrentLocationWeatherAsync(string ip)
        {
            var location =
                await _repository.GetLocationByIpAsync(ip);

            if (location == null ||
                location.Status != "success")
            {
                throw new Exception("Unable to determine location.");
            }

            var weather =
                await _repository.GetCurrentWeatherAsync(
                    location.Lat,
                    location.Lon);

            return new WeatherResponse
            {
                City = location.City,
                State = location.RegionName,
                Latitude = location.Lat,
                Longitude = location.Lon,
                Weather = weather
            };
        }

        public async Task<WeatherResponse> GetWeatherByZipCodeAsync(string zipCode)
        {
            var location =
                await _repository.GetLocationByZipAsync(zipCode);

            if (location == null)
            {
                throw new Exception($"Zip code {zipCode} not found.");
            }

            var weather =
                await _repository.GetCurrentWeatherAsync(
                    location.Latitude,
                    location.Longitude);

            return new WeatherResponse
            {
                City = location.Name,
                State = location.Admin1,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Weather = weather
            };
        }
    }
}
