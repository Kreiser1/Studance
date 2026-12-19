namespace Studance.Core.Models;

public sealed class AttendanceSnapshot
{
    public required Guid Id { get; set; }
    public DateOnly? ReportDate { get; set; }

    public required string StudentEmail { get; set; } = string.Empty;
    public required string StudentLastName { get; set; } = string.Empty;
    public required string StudentFirstName { get; set; } = string.Empty;
    public string? StudentMiddleName { get; set; }
    public required string DisciplineCode { get; set; } = string.Empty;
    public required string Group { get; set; } = string.Empty;

    public int CompletedLessonsGroup { get; set; }

    public int Attendances { get; set; }
    public int OnlineAttendances { get; set; }

    public int UnexcusedAbsences { get; set; }
    public int ExcusedAbsences { get; set; }
    public int SickAbsences { get; set; }

    public int UnmarkedCompletedLessonsStudent { get; set; }
}