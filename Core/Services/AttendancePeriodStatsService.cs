using Studance.Core.Models;
using Studance.Core.Models.AttendanceStats;

namespace Studance.Core.Services;

public partial class AttendanceStatsService // часть сервиса для работы с периодами
{
    public StudentPeriodStats GetByPeriod(AttendanceReport lastReport, AttendanceReport previousReport, string email)
    {
        StudentStats lastStats = GetByStudent(lastReport, email);
        StudentStats previousStats = GetByStudent(previousReport, email);
        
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
}