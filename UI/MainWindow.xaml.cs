namespace Studance.UI
{
	using System.Windows;
	using Studance.UI.SampleData;
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
			DataContext = JournalSample.Create();
		}
	}
}