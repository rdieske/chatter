using Microsoft.EntityFrameworkCore;
using Chatter.Shared;

namespace Chatter.Database;

public class TelemetryDbContext : DbContext
{
    public DbSet<SensorReadingEntity> Readings { get; set; }

    public string DbPath { get; }

    public TelemetryDbContext()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "telemetry.db");
    }

    // Constructor for DI
    public TelemetryDbContext(DbContextOptions<TelemetryDbContext> options) : base(options)
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "telemetry.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");
}
