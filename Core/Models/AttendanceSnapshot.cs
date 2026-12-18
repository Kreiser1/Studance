namespace Studance.Core.Models;

public class AttendanceSnapshot
{
    public Guid Id { get; set; }
    public DateOnly ReportDate { get; set; }

    public string StudentEmail { get; set; } = string.Empty;
    public string DisciplineCode { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;

    public int CompletedLessonsGroup { get; set; }

    public int Attendances { get; set; }
    public int OnlineAttendances { get; set; }

    public int UnexcusedAbsences { get; set; }
    public int ExcusedAbsences { get; set; }
    public int SickAbsences { get; set; }

    public int UnmarkedCompletedLessonsStudent { get; set; }
}