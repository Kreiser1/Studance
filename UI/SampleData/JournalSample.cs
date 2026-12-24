namespace Studance.UI.SampleData
{
	using Studance.UI.ViewModels;
	public static class JournalSample
	{
		public static MainViewModel Create()
		{
			MainViewModel viewModel = new MainViewModel(FillStatistics)
			{
				StudentName = "Тестовый Тест Тестович",
				GroupName = "Тестовая группа"
			};

			viewModel.Disciplines.Add("Все дисциплины");
			viewModel.Disciplines.Add("Linux для разработчиков");
			viewModel.Disciplines.Add("Администрирование баз данных в MS SQL");
			viewModel.Disciplines.Add("Алгоритмы и структуры данных");
			viewModel.Disciplines.Add("Введение в DevSecOps");
			viewModel.Disciplines.Add("Тестирование. Проектирование тестов");
			viewModel.Disciplines.Add("Язык программирования C#");
			viewModel.SelectedDiscipline = viewModel.Disciplines[0];

			return viewModel;
		}

		private static void FillStatistics(CalendarDayViewModel day)
		{
			DateTime today = DateTime.Today;

			if (!day.IsCurrentMonth || day.Date.Year != today.Year || day.Date.Month != today.Month || day.Date > today)
				return;

            switch (day.Date.Day)
            {
                case 9:
                    SetStatistics(day, 3, 3, null, null, null);
                    break;

                case 10:
                    SetStatistics(day, 2, 4, 1, 1, null);
                    break;

                case 11:
                    SetStatistics(day, 0, 2, null, 2, null);
                    break;

                case 12:
                    SetStatistics(day, 3, 4, null, null, 1);
                    break;

                case 14:
                    SetStatistics(day, 2, 3, 1, null, null);
                    break;

                case 15:
                    SetStatistics(day, 4, 4, null, null, null);
                    break;

                case 16:
                    SetStatistics(day, 1, 4, 1, 1, 1);
                    break;

                case 17:
                    SetStatistics(day, 2, 3, null, 1, null);
                    break;

                case 18:
                    SetStatistics(day, 0, 4, 2, 2, null);
                    break;
            }
        }

		private static void SetStatistics(CalendarDayViewModel day, int attended, int total, int? excused, int? unexcused, int? unmarked)
		{
			day.AttendedLessons = attended;
			day.TotalLessons = total;
			day.ExcusedAbsences = excused;
			day.UnexcusedAbsences = unexcused;
			day.UnmarkedLessons = unmarked;
		}
	}
}
