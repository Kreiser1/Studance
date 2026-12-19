namespace Studance.UI.SampleData
{
	using Studance.UI.ViewModels;
	public static class JournalSample
	{
		public static MainViewModel Create()
		{
			MainViewModel viewModel = new MainViewModel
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

			foreach (CalendarDayViewModel day in viewModel.Days)
			{
				if (!day.IsCurrentMonth || day.Date > DateTime.Today)
					continue;

                switch (day.Date.Day)
                {
                    case 9:
                        SetStatistics(day, 18, 27, 5, 1, 3);
                        break;
                    case 10:
                        SetStatistics(day, 21, 30, 5, 1, null);
                        break;
                    case 11:
                        SetStatistics(day, 23, 33, null, 2, null);
                        break;
                    case 12:
                        SetStatistics(day, 23, 35, null, null, null);
                        break;
                    case 14:
                        SetStatistics(day, 26, 39, 7, null, 3);
                        break;
                    case 15:
                        SetStatistics(day, 29, 42, null, null, 3);
                        break;
                    case 16:
                        SetStatistics(day, 31, 45, 8, 3, 3);
                        break;
                    case 17:
                        SetStatistics(day, 34, 49, 8, null, null);
                        break;
                    case 18:
                        SetStatistics(day, 37, 52, 8, 3, 4);
                        break;
                }
            }
			return viewModel;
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
