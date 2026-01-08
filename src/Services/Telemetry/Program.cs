using Chatter.Service.Telemetry;
using Chatter.Database;
using StackExchange.Redis;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

var redisConnectionString = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect($"{redisConnectionString},abortConnect=false"));

// Add Database
builder.Services.AddDbContext<TelemetryDbContext>();

var host = builder.Build();
host.Run();
