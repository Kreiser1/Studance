namespace Studance.UI.ViewModels
{
    public class StatisticsChangeViewModel
    {
        public string Title { get; }
        public int? PreviousValue { get; }
        public int CurrentValue { get; }
        public int Difference { get; }
        public bool IncreaseIsGood { get; }

        public string DifferenceText => Difference.ToString("+0;-0;0");

        public string ValuesText => $"({PreviousValue?.ToString() ?? "—"} → {CurrentValue})";

        public bool? IsImprovement
        {
            get
            {
                if (Difference == 0 || PreviousValue == null)
                    return null;

                if (IncreaseIsGood)
                    return Difference > 0;

                return Difference < 0;
            }
        }

        public StatisticsChangeViewModel(string title, int? previousValue, int currentValue, int difference, bool increaseIsGood)
        {
            Title = title;
            PreviousValue = previousValue;
            CurrentValue = currentValue;
            Difference = difference;
            IncreaseIsGood = increaseIsGood;
        }
    }
}
