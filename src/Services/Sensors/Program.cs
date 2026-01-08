using System.Text.Json;
using Chatter.Shared;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Redis
var redisConnectionString = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect($"{redisConnectionString},abortConnect=false"));

var app = builder.Build();

app.MapPost("/sensor/{type}", async (string type, SensorPayload payload, IConnectionMultiplexer redis) =>
{
    var db = redis.GetDatabase();
    var reading = new SensorReading(type, payload.Value, payload.Unit, DateTime.UtcNow);
    
    var json = JsonSerializer.Serialize(reading);
    await db.PublishAsync("telemetry", json);

    return Results.Accepted(value: reading);
});

app.Run();

public record SensorPayload(double Value, string Unit);
