using Chatter.Shared;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/weather", () =>
{
    // Simulate complex forecast usage
    var rng = new Random();
    var temp = rng.Next(-5, 35);
    var condition = temp > 20 ? "Sunny" : "Rainy";
    
    return new WeatherForecast("Berlin", condition, temp, temp > 20 ? 0.1 : 0.8);
});

app.Run();
