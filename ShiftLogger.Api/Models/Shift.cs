namespace ShiftLogger.Api.Models;

public class Shift
{
    public int Id { get; set;}
    public required string Name { get; set;}
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set;}
}