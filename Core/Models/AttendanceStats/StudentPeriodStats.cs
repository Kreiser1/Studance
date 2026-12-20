namespace Studance.Core.Models.AttendanceStats;

public sealed class StudentPeriodStats
{
    public required DateOnly PeriodStart { get; init; }
    public required DateOnly PeriodEnd { get; init; }
    public required string StudentEmail { get; init; }

    public required int TotalAbsences { get; init; }
    public required int TotalLessons { get; init; }

    public required int PeriodAbsences { get; init; }
    public required int PeriodLessons { get; init; }
    public int Attendances { get; init; }
    public int OnlineAttendances { get; init; }
    public int CompletedLessons { get; init; }

    public int UnexcusedAbsences { get; init; }
    public int ExcusedAbsences { get; init; }
    public int SickAbsences { get; init; }
    public int IndividualStudyPlanAbsences { get; init; }
    public int UnmarkedLessons { get; init; }
}