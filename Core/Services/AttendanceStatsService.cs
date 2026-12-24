using Studance.Core.Interfaces;
using Studance.Core.Models;
using Studance.Core.Models.AttendanceStats;

namespace Studance.Core.Services;

public partial class AttendanceStatsService(StudentService studentService)
{
    public StudentStats GetByStudent(AttendanceReport report, string email, string? group = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email не указан.");

        List<AttendanceSnapshot> studentRecords = report.Snapshots
            .Where(row => row.StudentEmail.Equals(email) &&
                          (group == null || row.Group == group))
            .ToList();

        if (studentRecords.Count == 0)
            throw new ArgumentException("Студент не найден.");

        List<DisciplineStats> disciplines = studentRecords
            .GroupBy(row => row.DisciplineCode)
            .Select(group =>
            {
                AttendanceSnapshot first = group.First();

                return new DisciplineStats
                {
                    DisciplineCode = first.DisciplineCode,
                    DisciplineName = first.DisciplineName,

                    Attendances = group.Sum(row =>
                        row.Attendances + row.OnlineAttendances + row.OnlineAttendancesWithoutPermission),
                    OnlineAttendances =  group.Sum(row => 
                        row.OnlineAttendances + row.OnlineAttendancesWithoutPermission),
                    
                    CompletedLessons = group.Sum(row => 
                        row.CompletedLessonsGroup),

                    UnexcusedAbsences = group.Sum(row => 
                        row.UnexcusedAbsences),

                    ExcusedAbsences = group.Sum(row =>
                        row.ExcusedAbsences + row.SickAbsences + row.IndividualStudyPlanAbsences),
                    
                    SickAbsences =  group.Sum(row => 
                        row.SickAbsences),
                    
                    IndividualStudyPlanAbsences = group.Sum(row =>
                        row.IndividualStudyPlanAbsences),
                    
                    UnmarkedLessons = group.Sum(row => 
                        row.UnmarkedCompletedLessonsStudent)
                };
            })
            .ToList();

        return new StudentStats
        {
            ReportDate = report.ReportDate,
            StudentEmail = email,
            Disciplines = disciplines,

            Attendances = disciplines.Sum(d => d.Attendances),
            OnlineAttendances = disciplines.Sum(d => d.OnlineAttendances),
            CompletedLessons = disciplines.Sum(d => d.CompletedLessons),

            UnexcusedAbsences = disciplines.Sum(d => d.UnexcusedAbsences),
            ExcusedAbsences = disciplines.Sum(d => d.ExcusedAbsences),
            SickAbsences = disciplines.Sum(d => d.SickAbsences),
            IndividualStudyPlanAbsences = disciplines.Sum(d => d.IndividualStudyPlanAbsences),
            UnmarkedLessons = disciplines.Sum(d => d.UnmarkedLessons)
        };
    }

    public List<StudentStats> GetByGroup(AttendanceReport report, string group)
    {
        List<string> emailsStudentFromGroup = studentService
            .GetStudentsByGroupAsync(group)
            .Result.Select(student => student.Email)
            .ToList();

        List<StudentStats> groupStats = new();
        foreach (string emailStudent in emailsStudentFromGroup)
        {
            groupStats.Add(GetByStudent(report, emailStudent));
        }
        return groupStats;
    }
    
    private StudentStats GetByStudentOrEmpty(
        AttendanceReport report, string email, string group)
    {
        bool exists = report.Snapshots.Any(row =>
            row.StudentEmail == email && row.Group == group);

        if (!exists)
        {
            return new StudentStats
            {
                ReportDate = report.ReportDate,
                StudentEmail = email,
                Disciplines = new List<DisciplineStats>(),

                Attendances = 0,
                OnlineAttendances = 0,
                CompletedLessons = 0,
                UnexcusedAbsences = 0,
                ExcusedAbsences = 0,
                SickAbsences = 0,
                IndividualStudyPlanAbsences = 0,
                UnmarkedLessons = 0
            };
        }

        return GetByStudent(report, email, group);
    }
    
    public List<DayOfWeekMissedShare> GetMissedShareByDayOfWeek(IReadOnlyList<MissedDayRecord> records)
    {
        if (records == null || records.Count == 0)
            return new List<DayOfWeekMissedShare>();

        List<DayOfWeekMissedShare> result = records
            .GroupBy(r => r.Date.DayOfWeek)
            .Select(group =>
            {
                int missed = group.Count(r => r.IsMissed);
                int total = group.Count();

                return new DayOfWeekMissedShare
                {
                    DayOfWeek = group.Key,
                    MissedCount = missed,
                    TotalCount = total
                };
            })
            .OrderBy(x => (int)x.DayOfWeek)
            .ToList();

        return result;
    }
    
    public List<AttendanceInsight> BuildInsights(
        IReadOnlyList<MissedDayRecord> records,
        double threshold = 0.5)
    {
        List<AttendanceInsight> insights = new List<AttendanceInsight>();
        List<MissedDayRecord> missedRecords = records
            .Where(r => r.IsMissed)
            .ToList();

        if (missedRecords.Count == 0)
            return insights;

        int morningMissed = missedRecords.Count(r => r.IsMorning);
        double morningShare = (double)morningMissed / missedRecords.Count;

        if (morningShare >= threshold)
            insights.Add(new AttendanceInsight { Text = "утренние пары", Percentage = morningShare });

        foreach (DayOfWeekMissedShare day in GetMissedShareByDayOfWeek(records))
        {
            if (day.TotalCount == 0)
                continue;

            double missedShare = (double)day.MissedCount / day.TotalCount;

            if (missedShare >= threshold)
                insights.Add(new AttendanceInsight
                {
                    Text = $"{DayNames[day.DayOfWeek]} пары",
                    Percentage = missedShare
                });
        }

        return insights;
    }
    
    private static readonly Dictionary<DayOfWeek, string> DayNames = new()
    {
        [DayOfWeek.Monday] = "понедельник",
        [DayOfWeek.Tuesday] = "вторник",
        [DayOfWeek.Wednesday] = "среда",
        [DayOfWeek.Thursday] = "четверг",
        [DayOfWeek.Friday] = "пятница",
        [DayOfWeek.Saturday] = "суббота",
        [DayOfWeek.Sunday] = "воскресенье"
    };
}