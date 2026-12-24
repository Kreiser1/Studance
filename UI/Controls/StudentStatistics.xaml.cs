using System;
using System.Windows;
using System.Windows.Controls;
using Studance.UI.Helpers;

namespace Studance.UI.Controls
{
    public partial class StudentStatistics : UserControl
    {
        public event EventHandler? BackRequested;

        public StudentStatistics()
        {
            InitializeComponent();

            StartDateComboBox.DropDownOpened += ComboBoxHelper.FixDropDown;
            EndDateComboBox.DropDownOpened += ComboBoxHelper.FixDropDown;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ReportsGrid_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (ChangesPanel == null)
                return;

            if (e.NewSize.Width >= 1250)
            {
                Grid.SetRow(ChangesPanel, 0);
                Grid.SetColumn(ChangesPanel, 1);

                ChangesPanel.Width = 410;
                ChangesPanel.Margin = new Thickness(14, 0, 0, 0);
            }
            else
            {
                Grid.SetRow(ChangesPanel, 1);
                Grid.SetColumn(ChangesPanel, 0);

                ChangesPanel.Width = double.NaN;
                ChangesPanel.Margin = new Thickness(0, 14, 0, 0);
            }
        }
    }
}
