namespace Studance.UI.ViewModels
{
	using System.Collections.ObjectModel;
	using Studance.Core.Interfaces;
	using Studance.Core.Models;
	using Studance.Data.Repositories;
    using Studance.Core.Services;
    using Studance.Core.Models.AttendanceStats;
    public class GroupListViewModel
	{
		private readonly IStudentRepository studentRepository = new StudentRepository();
        private AttendanceReport? report;
        private SortedDictionary<DateOnly, AttendanceReport> reports = new();
        public ObservableCollection<DateOnly> ReportDates { get; } = new();
        public ObservableCollection<string> Groups { get; } = new();
        public ObservableCollection<StudentRowViewModel> Students { get; } = new();
        public string? SelectedGroup { get; set; }

        public async Task LoadGroupsAsync(IEnumerable<IAttendanceDataSource> dataSources)
        {
            SortedDictionary<DateOnly, AttendanceReport> loadedReports = new();

            foreach (IAttendanceDataSource dataSource in dataSources)
            {
                AttendanceReport loadedReport = await Task.Run(() => dataSource.GetAsync());

                if (loadedReports.ContainsKey(loadedReport.ReportDate))
                    throw new ArgumentException($"Выбрано несколько выгрузок за {loadedReport.ReportDate:dd.MM.yyyy}.");

                loadedReports.Add(loadedReport.ReportDate, loadedReport);
            }

            if (loadedReports.Count == 0)
                return;

            reports = loadedReports;
            report = reports.Values.Last();

            SelectedGroup = null;
            Groups.Clear();
            Students.Clear();
            ReportDates.Clear();

            foreach (DateOnly date in reports.Keys)
            {
                ReportDates.Add(date);
            }

            List<string> groups = report.Snapshots.Select(row => row.Group)
                .Where(group => !string.IsNullOrWhiteSpace(group))
                .Distinct()
                .OrderBy(group => group)
                .ToList();

            foreach (string group in groups)
            {
                Groups.Add(group);
            }
        }

        public async Task LoadStudentsAsync(DateOnly? startDate = null, DateOnly? endDate = null)
        {
            Students.Clear();

            if (report == null || string.IsNullOrWhiteSpace(SelectedGroup))
                return;

            string group = SelectedGroup;

            AttendanceReport currentReport = report;
            AttendanceReport? previousReport = null;

            if (startDate.HasValue && endDate.HasValue)
            {
                if (startDate.Value >= endDate.Value)
                    return;

                currentReport = reports[endDate.Value];
                previousReport = reports[startDate.Value];
            }

            IReadOnlyList<Student> students = await studentRepository.GetByGroupAsync(currentReport.Snapshots, group);

            StudentService studentService = new StudentService(new LoadedReportSource(currentReport));

            AttendanceStatsService statsService = new AttendanceStatsService(studentService);

            Dictionary<string, StudentStats>? statistics = null;

            Dictionary<string, StudentPeriodStats>? periodStatistics = null;

            if (previousReport == null)
            {
                statistics = statsService.GetByGroup(currentReport, group)
                    .ToDictionary(student => student.StudentEmail);
            }
            else
            {
                periodStatistics = statsService.GetGroupStatsByPeriod(currentReport, previousReport, group)
                    .ToDictionary(student => student.StudentEmail);
            }

            foreach (Student student in students.OrderBy(student => student.LastName)
                .ThenBy(student => student.FirstName)
                .ThenBy(student => student.MiddleName))
            {
                Students.Add(new StudentRowViewModel
                {
                    Student = student,
                    Statistics = statistics?[student.Email],
                    PeriodStatistics = periodStatistics?[student.Email]
                });
            }
        }

        public StudentStatisticsViewModel CreateStudentStatistics(StudentRowViewModel student)
        {
            if (report == null || string.IsNullOrWhiteSpace(SelectedGroup))
                throw new InvalidOperationException("Группа не выбрана.");

            StudentService studentService = new StudentService(new LoadedReportSource(report));

            AttendanceStatsService statsService = new AttendanceStatsService(studentService);

            return new StudentStatisticsViewModel(student, SelectedGroup, reports, statsService);
        }

        private sealed class LoadedReportSource : IAttendanceDataSource
        {
            private readonly AttendanceReport report;

            public LoadedReportSource(AttendanceReport report)
            {
                this.report = report;
            }

            public Task<AttendanceReport> GetAsync()
            {
                return Task.FromResult(report);
            }
        }
    }
}
