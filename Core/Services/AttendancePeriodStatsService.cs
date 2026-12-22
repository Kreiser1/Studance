using Studance.Core.Models;
using Studance.Core.Models.AttendanceStats;

namespace Studance.Core.Services;

public partial class AttendanceStatsService // часть сервиса для работы с периодами
{
    public StudentPeriodStats GetByPeriod(AttendanceReport lastReport,
        AttendanceReport previousReport,
        string email,
        string group)
    {
        StudentStats lastStats = GetByStudent(lastReport, email, group);
        StudentStats previousStats = GetByStudentOrEmpty(previousReport, email, group);
        
        return new()
        {
            PeriodStart = previousReport.ReportDate,
            PeriodEnd = lastReport.ReportDate,
            StudentEmail = email,
            TotalAbsences = lastStats.UnexcusedAbsences,
            TotalLessons = lastStats.CompletedLessons,
            PeriodAbsences = lastStats.UnexcusedAbsences - previousStats.UnexcusedAbsences,
            PeriodLessons = lastStats.CompletedLessons - previousStats.CompletedLessons,
            Attendances = lastStats.Attendances - previousStats.Attendances,
            OnlineAttendances = lastStats.OnlineAttendances - previousStats.OnlineAttendances,
            CompletedLessons = lastStats.CompletedLessons - previousStats.CompletedLessons,
            UnexcusedAbsences = lastStats.UnexcusedAbsences - previousStats.UnexcusedAbsences,
            ExcusedAbsences = lastStats.ExcusedAbsences - previousStats.ExcusedAbsences,
            SickAbsences = lastStats.SickAbsences - previousStats.SickAbsences,
            IndividualStudyPlanAbsences = lastStats.IndividualStudyPlanAbsences - previousStats.IndividualStudyPlanAbsences,
            UnmarkedLessons = lastStats.UnmarkedLessons - previousStats.UnmarkedLessons,
        };
    }

    public List<StudentPeriodStats> GetGroupStatsByPeriod(AttendanceReport lastReport, AttendanceReport previousReport,
        string group)
    {
        List<string> emails = lastReport.Snapshots
            .Where(snapshot => snapshot.Group == group)
            .Select(snapshot => snapshot.StudentEmail)
            .Distinct()
            .ToList();

        List<StudentPeriodStats> groupPeriodStats = new();

        foreach (string email in emails)
        {
            groupPeriodStats.Add(
                GetByPeriod(lastReport, previousReport, email, group));
        }

        return groupPeriodStats;
    }
}