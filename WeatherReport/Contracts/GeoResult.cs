namespace WeatherReport.Contracts
{
    public class GeoResult
    {
        public string Name { get; set; } = "";
        public string Admin1 { get; set; } = "";
        public string Country { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class GeoResponse
    {
        public List<GeoResult>? Results { get; set; }
    }
}
