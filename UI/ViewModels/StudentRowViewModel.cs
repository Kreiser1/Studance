namespace Studance.UI.ViewModels
{
    using Studance.Core.Models;
    using Studance.Core.Models.AttendanceStats;
    public class StudentRowViewModel
    {
        public required Student Student { get; set; }
        public required StudentStats Statistics { get; set; }
        public string FullName => $"{Student.LastName} {Student.FirstName} {Student.MiddleName}".Trim();
        public string Email => Student.Email;
        public string AttendanceText => $"{Statistics.Attendances}/{Statistics.CompletedLessons}";
        public int UnexcusedAbsences => Statistics.UnexcusedAbsences;
    }
}
