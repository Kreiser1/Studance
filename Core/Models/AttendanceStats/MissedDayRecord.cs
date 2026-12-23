namespace Studance.Core.Models.AttendanceStats;

public sealed class MissedDayRecord
{
    public required string StudentEmail { get; init; }
    public required DateOnly Date { get; init; }
    public bool IsMissed { get; init; }
    public bool IsMorning { get; init; }
}