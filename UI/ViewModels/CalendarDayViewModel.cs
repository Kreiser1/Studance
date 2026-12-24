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

        public int? MissedLessons
        {
            get
            {
                if (TotalLessons == null || TotalLessons == 0)
                    return null;

                return (ExcusedAbsences ?? 0) + (UnexcusedAbsences ?? 0);
            }
        }

        public bool HasAbsences => MissedLessons is > 0;
    }
}
