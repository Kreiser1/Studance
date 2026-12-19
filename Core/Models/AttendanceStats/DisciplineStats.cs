namespace Studance.Core.Models.AttendanceStats;

public class DisciplineStats
{
    public required string DisciplineCode { get; set; }
    public required string DisciplineName { get; set; }

    public int Attendances { get; set; }
    public int OnlineAttendances { get; set; }
    public int CompletedLessons { get; set; }

    public int UnexcusedAbsences { get; set; }
    public int ExcusedAbsences { get; set; }
    public int SickAbsences { get; set; }
    public int IndividualStudyPlanAbsences { get; set; }
    public int UnmarkedLessons { get; set; }
}