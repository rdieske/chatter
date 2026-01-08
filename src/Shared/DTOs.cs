namespace Chatter.Shared;

public record SensorReading(string SensorType, double Value, string Unit, DateTime Timestamp);

public record WeatherForecast(string City, string Condition, double TemperatureC, double ChanceOfRain);
