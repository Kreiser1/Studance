using Studance.Core.Models;
using Studance.Core.Models.AttendanceStats;

namespace Studance.Core.Services;

public sealed class AttendanceHistoryService(
    AttendanceStatsService statsService)
{
    public IReadOnlyList<StudentStats> GetHistory(
        IEnumerable<AttendanceReport> reports,
        string email)
    {
        if (reports == null)
            throw new ArgumentNullException(nameof(reports));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email не указан.");

        return reports
            .Select(report => statsService.GetByStudent(report, email))
            .OrderBy(stats => stats.ReportDate)
            .ToList();
    }
}