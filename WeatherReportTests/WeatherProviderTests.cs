using System;
using System.Threading.Tasks;
using Moq;
using Xunit;
using WeatherReport.Contracts;
using WeatherReport.Providers;
using WeatherReport.Repositories;

namespace WeatherReportTests
{
    public class WeatherProviderTests
    {
        [Fact]
        public async Task GetCurrentLocationWeatherAsync_ReturnsWeatherResponse_WhenRepositoryReturnsSuccess()
        {
            var mockRepo = new Mock<IWeatherRepository>();

            var ipLocation = new IpLocationResponse
            {
                Status = "success",
                City = "TestCity",
                RegionName = "TestState",
                Lat = 12.34,
                Lon = 56.78
            };

            var fakeWeather = new { temperature = 42 };

            mockRepo.Setup(r => r.GetLocationByIpAsync(It.IsAny<string>()))
                    .ReturnsAsync(ipLocation);

            mockRepo.Setup(r => r.GetCurrentWeatherAsync(ipLocation.Lat, ipLocation.Lon))
                    .ReturnsAsync(fakeWeather);

            var provider = new WeatherProvider(mockRepo.Object);

            var result = await provider.GetCurrentLocationWeatherAsync("1.2.3.4");

            Assert.Equal("TestCity", result.City);
            Assert.Equal("TestState", result.State);
            Assert.Equal(12.34, result.Latitude);
            Assert.Equal(56.78, result.Longitude);
            Assert.Equal(fakeWeather, result.Weather);
        }

        [Fact]
        public async Task GetCurrentLocationWeatherAsync_Throws_WhenLocationIsNull()
        {
            var mockRepo = new Mock<IWeatherRepository>();
            mockRepo.Setup(r => r.GetLocationByIpAsync(It.IsAny<string>()))
                    .ReturnsAsync((IpLocationResponse?)null);

            var provider = new WeatherProvider(mockRepo.Object);

            await Assert.ThrowsAsync<Exception>(() => provider.GetCurrentLocationWeatherAsync("1.2.3.4"));
        }

        [Fact]
        public async Task GetWeatherByZipCodeAsync_Throws_WhenLocationNull()
        {
            var mockRepo = new Mock<IWeatherRepository>();
            mockRepo.Setup(r => r.GetLocationByZipAsync(It.IsAny<string>()))
                    .ReturnsAsync((GeoResult?)null);

            var provider = new WeatherProvider(mockRepo.Object);

            var ex = await Assert.ThrowsAsync<Exception>(() => provider.GetWeatherByZipCodeAsync("99999"));
            Assert.Contains("99999", ex.Message);
        }
    }
}