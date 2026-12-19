namespace Studance.UI.Controls
{
	using System.Windows;
	using System.Windows.Controls;
	public partial class AttendanceCalendar : UserControl
	{
		public AttendanceCalendar()
		{
			InitializeComponent();
		}

		private void DisciplineComboBox_Loaded(object sender, RoutedEventArgs e)
		{
			if (sender is ComboBox comboBox)
			{
				if (comboBox.Template?.FindName("DropDownBorder", comboBox) is Border border)
					border.Effect = null;
			}
		}
	}
}
