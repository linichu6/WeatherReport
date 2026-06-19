namespace WeatherReport.Contracts;
public class WeatherResponse
{
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public object? Weather { get; set; }
}