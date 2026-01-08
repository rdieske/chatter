using System.Text.Json;
using Chatter.Shared;
using StackExchange.Redis;

namespace Chatter.Service.Telemetry;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConnectionMultiplexer _redis;

    public Worker(ILogger<Worker> logger, IConnectionMultiplexer redis)
    {
        _logger = logger;
        _redis = redis;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var sub = _redis.GetSubscriber();
        var channel = RedisChannel.Literal("telemetry");

        // Retry Logic for Startup
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await sub.SubscribeAsync(channel, (ch, msg) =>
                {
                    try 
                    {
                        var reading = JsonSerializer.Deserialize<SensorReading>(msg.ToString());
                        if (reading != null)
                        {
                            _logger.LogInformation($"[Telemetry Saver] Received: {reading.SensorType} = {reading.Value}{reading.Unit} at {reading.Timestamp}");
                            // TODO: TextFile or SQLite save here.
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing message");
                    }
                });

                _logger.LogInformation("Telemetry Service Initialized - Listening on 'telemetry' channel.");
                break; // Successfully subscribed
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Failed to subscribe to Redis: {ex.Message}. Retrying in 5s...");
                await Task.Delay(5000, stoppingToken);
            }
        }

        // Keep alive
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }
}
