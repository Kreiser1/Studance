namespace Studance.UI.ViewModels
{
    using Studance.Core.Models;
    using Studance.Core.Models.AttendanceStats;
    public class StudentRowViewModel
    {
        public required Student Student { get; set; }

        public StudentStats? Statistics { get; set; }
        public StudentPeriodStats? PeriodStatistics { get; set; }

        public string FullName => $"{Student.LastName} {Student.FirstName} {Student.MiddleName}".Trim();

        public string Email => Student.Email;

        public string AttendanceText => $"{Statistics?.Attendances}/{Statistics?.CompletedLessons}";

        public int UnexcusedAbsences => Statistics?.UnexcusedAbsences ?? 0;

        public string PeriodRatio => $"{PeriodStatistics?.PeriodAbsences}/{PeriodStatistics?.PeriodLessons}";

        public string PeriodAttendances => $"{PeriodStatistics?.Attendances:+0;-0;0}";

        public string PeriodAbsences => $"{PeriodStatistics?.UnexcusedAbsences:+0;-0;0}";

        public string PeriodOnline => $"{PeriodStatistics?.OnlineAttendances:+0;-0;0}";
    }
}