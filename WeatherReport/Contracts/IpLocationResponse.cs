namespace WeatherReport.Contracts
{
    public class IpLocationResponse
    {
        public string Status { get; set; } = "";
        public string City { get; set; } = "";
        public string RegionName { get; set; } = "";
        public double Lat { get; set; }
        public double Lon { get; set; }
    }
}
