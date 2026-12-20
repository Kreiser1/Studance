namespace Studance.UI.ViewModels
{
	using System.Collections.ObjectModel;
	using Studance.Core.Interfaces;
	using Studance.Core.Models;
	using Studance.Data.Repositories;
	public class GroupListViewModel
	{
		private readonly IStudentRepository studentRepository = new StudentRepository();
		private IReadOnlyList<AttendanceSnapshot> table = new List<AttendanceSnapshot>();
		public ObservableCollection<string> Groups { get; } = new();
		public ObservableCollection<Student> Students { get; } = new();
		public string? SelectedGroup { get; set; }

		public async Task LoadGroupsAsync(IAttendanceDataSource dataSource)
		{
            table = await Task.Run(() => dataSource.GetAllAsync());

            SelectedGroup = null;
			Groups.Clear();
			Students.Clear();

			List<string> groups = table.Select(row => row.Group)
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

			if (string.IsNullOrWhiteSpace(SelectedGroup))
				return;

			IReadOnlyList<Student> students = await studentRepository.GetByGroupAsync(table, SelectedGroup);

			foreach (Student student in students.OrderBy(student => student.LastName)
				.ThenBy(student => student.FirstName)
				.ThenBy(student => student.MiddleName))
			{
				Students.Add(student);
			}
		}
	}
}
