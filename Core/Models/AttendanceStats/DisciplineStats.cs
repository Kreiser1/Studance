namespace Studance.Core.Models.AttendanceStats;

public sealed class DisciplineStats
{
    public required string DisciplineCode { get; init; }
    public required string DisciplineName { get; init; }

    public required int Attendances { get; init; }
    public required int OnlineAttendances { get; init; }
    public required int CompletedLessons { get; init; }

    public required int UnexcusedAbsences { get; init; }
    public required int ExcusedAbsences { get; init; }
    public required int SickAbsences { get; init; }
    public required int IndividualStudyPlanAbsences { get; init; }
    public required int UnmarkedLessons { get; init; }
}