namespace Studance.Core.Models;

public sealed class AttendanceSnapshot
{
    public required Guid Id { get; set; }
    public DateOnly? ReportDate { get; set; }

    public required string StudentEmail { get; set; }
    public required string StudentLastName { get; set; }
    public required string StudentFirstName { get; set; }
    public string? StudentMiddleName { get; set; }
    public required string DisciplineCode { get; set; }
    public required string DisciplineName { get; set; }
    public required string Group { get; set; }

    public int CompletedLessonsGroup { get; set; }

    public int Attendances { get; set; }
    public int OnlineAttendances { get; set; }
    public int OnlineAttendancesWithoutPermission { get; set; }

    public int UnexcusedAbsences { get; set; }
    public int ExcusedAbsences { get; set; }
    public int SickAbsences { get; set; }
    public int IndividualStudyPlanAbsences { get; set; }

    public int UnmarkedCompletedLessonsStudent { get; set; }
}