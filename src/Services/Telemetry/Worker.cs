using System.Text.Json;
using Chatter.Shared;
using StackExchange.Redis;

using Chatter.Database;

namespace Chatter.Service.Telemetry;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConnectionMultiplexer _redis;
    private readonly IServiceScopeFactory _scopeFactory;

    public Worker(ILogger<Worker> logger, IConnectionMultiplexer redis, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _redis = redis;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Ensure Database Created
        using (var scope = _scopeFactory.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TelemetryDbContext>();
            // For MVP, just EnsureCreated. For prod, use migrations.
            await db.Database.EnsureCreatedAsync(stoppingToken);
            _logger.LogInformation($"Database initialized at: {db.DbPath}");
        }

        var sub = _redis.GetSubscriber();
        var channel = RedisChannel.Literal("telemetry");

        // Retry Logic for Startup
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await sub.SubscribeAsync(channel, async (ch, msg) =>
                {
                    try 
                    {
                        var reading = JsonSerializer.Deserialize<SensorReading>(msg.ToString());
                        if (reading != null)
                        {
                            _logger.LogInformation($"[Telemetry Saver] Received: {reading.SensorType} = {reading.Value}{reading.Unit}");
                            
                            using var scope = _scopeFactory.CreateScope();
                            var db = scope.ServiceProvider.GetRequiredService<TelemetryDbContext>();
                            
                            var entity = new SensorReadingEntity
                            {
                                SensorType = reading.SensorType,
                                Value = reading.Value,
                                Unit = reading.Unit,
                                Timestamp = reading.Timestamp
                            };
                            
                            db.Readings.Add(entity);
                            await db.SaveChangesAsync();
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
