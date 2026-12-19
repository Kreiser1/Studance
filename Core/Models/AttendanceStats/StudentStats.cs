namespace Studance.Core.Models.AttendanceStats;

public class StudentStats
{
    public required string StudentEmail { get; set; } 

    public IReadOnlyList<DisciplineStats> Disciplines { get; set; }
        = new List<DisciplineStats>();

    public int Attendances { get; set; }
    public int OnlineAttendances { get; set; }
    public int CompletedLessons { get; set; }

    public int UnexcusedAbsences { get; set; }
    public int ExcusedAbsences { get; set; }
    public int SickAbsences { get; set; }
    public int IndividualStudyPlanAbsences { get; set; }
    public int UnmarkedLessons { get; set; }
}