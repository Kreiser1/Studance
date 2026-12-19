namespace Studance.UI.ViewModels
{
	using System.Globalization;
	using System.ComponentModel;
	using System.Windows.Input;
	using Studance.UI.Commands;
	public class MainViewModel : INotifyPropertyChanged
	{
		public required string StudentName { get; set; }
		public required string GroupName { get; set; }
		public List<string> Disciplines { get; set; } = new();
		public string? SelectedDiscipline { get; set; }
		public string MonthTitle { get; private set; } = string.Empty;
		public List<CalendarDayViewModel> Days { get; private set; } = new();
		private DateTime currentMonth;
		private readonly Action<CalendarDayViewModel>? fillDay;
		public ICommand PreviousMonthCommand { get; }
		public ICommand NextMonthCommand { get; }
		public ICommand TodayCommand { get; }
		public event PropertyChangedEventHandler? PropertyChanged;

		public MainViewModel(Action<CalendarDayViewModel>? fillDay = null)
		{
			this.fillDay = fillDay;

			PreviousMonthCommand = new RelayCommand(PreviousMonth);
			NextMonthCommand = new RelayCommand(NextMonth);
			TodayCommand = new RelayCommand(GoToToday);

			GoToToday();
		}

		private void PreviousMonth()
		{
			currentMonth = currentMonth.AddMonths(-1);
			UpdateCalendar();
		}

		private void NextMonth()
		{
			currentMonth = currentMonth.AddMonths(1);
			UpdateCalendar();
		}

		private void GoToToday()
		{
			DateTime today = DateTime.Today;
			currentMonth = new DateTime(today.Year, today.Month, 1);

			UpdateCalendar();
		}

		private void UpdateCalendar()
		{
			DateTime today = DateTime.Today;

			CultureInfo culture = new CultureInfo("ru-RU");

			MonthTitle = culture.TextInfo.ToTitleCase(currentMonth.ToString("MMMM yyyy", culture));

			int offset = ((int)currentMonth.DayOfWeek + 6) % 7;
			int daysInMonth = DateTime.DaysInMonth(currentMonth.Year, currentMonth.Month);

			int weeks = (offset + daysInMonth + 6) / 7;

			DateTime startDate = currentMonth.AddDays(-offset);

			Days = new List<CalendarDayViewModel>();

			for (int i = 0; i < weeks * 7; i++)
			{
				DateTime date = startDate.AddDays(i);

				CalendarDayViewModel day = new CalendarDayViewModel
				{
					Date = date,
					IsToday = date == today,
					IsCurrentMonth = date.Month == currentMonth.Month
				};

				fillDay?.Invoke(day);
				Days.Add(day);
			}

			PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(MonthTitle)));

			PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(Days)));
		}
	}
}
