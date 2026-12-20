namespace Studance.Core.Models;

public sealed class AttendanceReport
{
    public required DateOnly ReportDate { get; init; }
    public required IReadOnlyList<AttendanceSnapshot> Snapshots { get; init; }
}