namespace Studance.UI.ViewModels
{
	using System.Globalization;
	public class MainViewModel
	{
		public string StudentName { get; set; } = string.Empty;
		public string GroupName { get; set; } = string.Empty;
		public List<string> Disciplines { get; set; } = new();
		public string? SelectedDiscipline { get; set; }
		public string MonthTitle { get; set; }
		public List<CalendarDayViewModel> Days { get; set; } = new();

		public MainViewModel()
		{
			DateTime today = DateTime.Today;

			CultureInfo culture = new CultureInfo("ru-RU");

			MonthTitle = culture.TextInfo.ToTitleCase(
				today.ToString("MMMM yyyy", culture));

			DateTime firstDay = new DateTime(today.Year, today.Month, 1);

			int offset = ((int)firstDay.DayOfWeek + 6) % 7;
			int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
			int weeks = (offset + daysInMonth + 6) / 7;

			DateTime startDate = firstDay.AddDays(-offset);

			for (int i = 0; i < weeks * 7; i++)
			{
				DateTime date = startDate.AddDays(i);
				Days.Add(new CalendarDayViewModel
				{
					Date = date,
					IsToday = date == today,
					IsCurrentMonth = date.Month == today.Month
				});
			}
		}
	}
}
