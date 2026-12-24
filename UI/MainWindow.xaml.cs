namespace Studance.UI
{
    using System.Windows;
    using Studance.UI.SampleData;
    using Studance.UI.Views;

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = JournalSample.Create();
        }

        private void OpenMailingWindow_Click(object sender, RoutedEventArgs e)
        {
            MailingWindow window = new()
            {
                Owner = this
            };

            window.ShowDialog();
        }
    }
}