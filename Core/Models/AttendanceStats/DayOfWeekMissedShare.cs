namespace Studance.Core.Models.AttendanceStats;

public sealed class DayOfWeekMissedShare
{
    public required DayOfWeek DayOfWeek { get; init; }
    public required int MissedCount { get; init; }
    public required int TotalCount { get; init; }
    
    public double Share => TotalCount == 0 ? 0 : (double)MissedCount / TotalCount;
    public string Ratio => $"{MissedCount}/{TotalCount}";
}