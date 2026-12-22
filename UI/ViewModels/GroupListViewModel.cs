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
        public ObservableCollection<string> Groups { get; } = new();
        public ObservableCollection<StudentRowViewModel> Students { get; } = new();
        public string? SelectedGroup { get; set; }

		public async Task LoadGroupsAsync(IAttendanceDataSource dataSource)
		{
            report = await Task.Run(() => dataSource.GetAsync());

            SelectedGroup = null;
			Groups.Clear();
			Students.Clear();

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

		public async Task LoadStudentsAsync()
		{
			Students.Clear();

            if (report == null || string.IsNullOrWhiteSpace(SelectedGroup))
                return;

            IReadOnlyList<Student> students = await studentRepository.GetByGroupAsync(report.Snapshots, SelectedGroup);

            StudentService studentService = new StudentService(new LoadedReportSource(report));

            AttendanceStatsService statsService = new AttendanceStatsService(studentService);

            Dictionary<string, StudentStats> statistics = statsService.GetByGroup(report, SelectedGroup)
                .ToDictionary(student => student.StudentEmail);

            foreach (Student student in students.OrderBy(student => student.LastName)
				.ThenBy(student => student.FirstName)
				.ThenBy(student => student.MiddleName))
			{
                Students.Add(new StudentRowViewModel
                {
                    Student = student,
                    Statistics = statistics[student.Email]
                });
            }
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
