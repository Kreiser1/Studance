namespace Studance.UI.ViewModels
{
    using Studance.Core.Models;
    using Studance.Core.Models.AttendanceStats;
    using Studance.Core.Services;
    using System.ComponentModel;
    public class StudentStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly IReadOnlyDictionary<DateOnly, AttendanceReport> reports;
        private readonly AttendanceStatsService statsService;
        private DateOnly? startDate;
        private DateOnly? endDate;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string StatisticsMessage { get; private set; } = string.Empty;

        public string FullName { get; }
        public string Email { get; }
        public string GroupName { get; }

        public List<DateOnly> ReportDates { get; }

        public DateOnly? StartDate
        {
            get => startDate;
            set
            {
                if (startDate == value)
                    return;

                startDate = value;
                UpdateStatistics();
            }
        }

        public DateOnly? EndDate
        {
            get => endDate;
            set
            {
                if (endDate == value)
                    return;

                endDate = value;
                UpdateStatistics();
            }
        }

        public StudentStats? PreviousStatistics { get; private set; }
        public StudentStats? CurrentStatistics { get; private set; }
        public StudentPeriodStats? PeriodStatistics { get; private set; }
        public List<StatisticsChangeViewModel> Changes { get; private set; } = new();

        public StudentStatisticsViewModel(StudentRowViewModel student, string groupName, IReadOnlyDictionary<DateOnly, AttendanceReport> reports, AttendanceStatsService statsService)
        {
            this.reports = reports;
            this.statsService = statsService;

            FullName = student.FullName;
            Email = student.Email;
            GroupName = groupName;

            ReportDates = reports.Keys.OrderBy(date => date).ToList();

            if (ReportDates.Count >= 2)
                startDate = student.PeriodStatistics?.PeriodStart ?? ReportDates[ReportDates.Count - 2];

            if (ReportDates.Count >= 1)
                endDate = student.PeriodStatistics?.PeriodEnd ?? ReportDates[ReportDates.Count - 1];

            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            PreviousStatistics = null;
            CurrentStatistics = null;
            PeriodStatistics = null;
            StatisticsMessage = string.Empty;

            if (!endDate.HasValue)
                StatisticsMessage = "Выберите конечную дату";
            else if (startDate.HasValue && startDate.Value >= endDate.Value)
                StatisticsMessage = "Начальная дата должна быть раньше конечной";
            else
            {
                AttendanceReport currentReport = reports[endDate.Value];

                bool currentExists = currentReport.Snapshots.Any(row => row.StudentEmail == Email && row.Group == GroupName);

                if (!currentExists)
                    StatisticsMessage = "Студент отсутствует в выбранной выгрузке";
                else
                {
                    CurrentStatistics = statsService.GetByStudent(currentReport, Email, GroupName);

                    if (startDate.HasValue)
                    {
                        AttendanceReport previousReport = reports[startDate.Value];

                        bool previousExists = previousReport.Snapshots.Any(row => row.StudentEmail == Email && row.Group == GroupName);

                        if (previousExists)
                            PreviousStatistics = statsService.GetByStudent(previousReport, Email, GroupName);
                        else
                            StatisticsMessage = "Студент отсутствует в первой выгрузке. Изменения рассчитаны от нуля";

                        PeriodStatistics = statsService.GetByPeriod(currentReport, previousReport, Email, GroupName);
                    }
                    else
                    {
                        StatisticsMessage = "Для сравнения необходимы две выгрузки";
                    }
                }
            }

            UpdateChanges();

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Changes)));

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PreviousStatistics)));

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentStatistics)));

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PeriodStatistics)));

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatisticsMessage)));
        }

        private void UpdateChanges()
        {
            Changes = new List<StatisticsChangeViewModel>();

            if (CurrentStatistics == null || PeriodStatistics == null)
                return;

            StudentStats? previous = PreviousStatistics;
            StudentStats current = CurrentStatistics;
            StudentPeriodStats period = PeriodStatistics;

            Changes.Add(new StatisticsChangeViewModel("Посещения", previous?.Attendances, current.Attendances, period.Attendances, true));

            Changes.Add(new StatisticsChangeViewModel("Всего пар", previous?.CompletedLessons, current.CompletedLessons, period.CompletedLessons, true));

            Changes.Add(new StatisticsChangeViewModel("Онлайн", previous?.OnlineAttendances, current.OnlineAttendances, period.OnlineAttendances, true));

            Changes.Add(new StatisticsChangeViewModel("Пропуски без причины", previous?.UnexcusedAbsences, current.UnexcusedAbsences, period.UnexcusedAbsences, false));

            Changes.Add(new StatisticsChangeViewModel("Пропуски по уважительной причине", previous?.ExcusedAbsences, current.ExcusedAbsences, period.ExcusedAbsences, false));

            Changes.Add(new StatisticsChangeViewModel("Пропуски по болезни", previous?.SickAbsences, current.SickAbsences, period.SickAbsences, false));

            Changes.Add(new StatisticsChangeViewModel("Пропуски по ИУП", previous?.IndividualStudyPlanAbsences, current.IndividualStudyPlanAbsences, period.IndividualStudyPlanAbsences, false));

            Changes.Add(new StatisticsChangeViewModel("Неотмеченные пары", previous?.UnmarkedLessons, current.UnmarkedLessons, period.UnmarkedLessons, false));
        }
    }
}
