using System.ComponentModel.DataAnnotations;

namespace Chatter.Database;

public class SensorReadingEntity
{
    [Key]
    public int Id { get; set; }
    public string SensorType { get; set; } = string.Empty;
    public double Value { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
