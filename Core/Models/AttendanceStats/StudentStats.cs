namespace Studance.Core.Models.AttendanceStats;

public sealed class StudentStats
{
    public required string StudentEmail { get; set; } 
    public required string StudentEmail { get; init; }
    public required IReadOnlyList<DisciplineStats> Disciplines { get; init; }

    public IReadOnlyList<DisciplineStats> Disciplines { get; set; }
        = new List<DisciplineStats>();
    public required int Attendances { get; init; }
    public required int OnlineAttendances { get; init; }
    public required int CompletedLessons { get; init; }

    public int Attendances { get; set; }
    public int OnlineAttendances { get; set; }
    public int CompletedLessons { get; set; }

    public int UnexcusedAbsences { get; set; }
    public int ExcusedAbsences { get; set; }
    public int SickAbsences { get; set; }
    public int IndividualStudyPlanAbsences { get; set; }
    public int UnmarkedLessons { get; set; }
    public required int UnexcusedAbsences { get; init; }
    public required int ExcusedAbsences { get; init; }
    public required int SickAbsences { get; init; }
    public required int IndividualStudyPlanAbsences { get; init; }
    public required int UnmarkedLessons { get; init; }
}