namespace Studance.Core.Models.AttendanceStats;

public sealed class StudentStats
{
    public required DateOnly ReportDate { get; init; }
    public required string StudentEmail { get; init; }
    public required IReadOnlyList<DisciplineStats> Disciplines { get; init; }

    public required int Attendances { get; init; }
    public required int OnlineAttendances { get; init; }
    public required int CompletedLessons { get; init; }

    public required int UnexcusedAbsences { get; init; }
    public required int ExcusedAbsences { get; init; }
    public required int SickAbsences { get; init; }
    public required int IndividualStudyPlanAbsences { get; init; }
    public required int UnmarkedLessons { get; init; }
}