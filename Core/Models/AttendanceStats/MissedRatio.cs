namespace Studance.Core.Models.AttendanceStats;

public class MissedRatio
{
    public required string StudentEmail { get; set; }
    public required string DisciplineCode { get; set; }
    public int Missed { get; set; }
    public int Total { get; set; }
    public string Ratio => $"{Missed}/{Total}";
}