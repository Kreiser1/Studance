namespace Studance.UI.ViewModels
{
	public class CalendarDayViewModel
	{
		public DateTime Date { get; set; }
		public bool IsToday { get; set; }
		public bool IsCurrentMonth { get; set; }

		public int? AttendedLessons { get; set; }
		public int? TotalLessons { get; set; }
		public int? ExcusedAbsences { get; set; }
		public int? UnexcusedAbsences { get; set; }
		public int? UnmarkedLessons { get; set; }
	}
}
