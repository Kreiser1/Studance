using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Studance.Data.ExcelDataSourses;
using Studance.UI.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Studance.UI.Helpers;

namespace Studance.UI.Controls
{
	public partial class GroupList : UserControl
	{
        public GroupList()
        {
            InitializeComponent();

            GroupComboBox.DropDownOpened += ComboBoxHelper.FixDropDown;
            StatisticsModeComboBox.DropDownOpened += ComboBoxHelper.FixDropDown;
            StartDateComboBox.DropDownOpened += ComboBoxHelper.FixDropDown;
            EndDateComboBox.DropDownOpened += ComboBoxHelper.FixDropDown;
        }

        private void SetStatisticsMode(bool isPeriod)
        {
            Visibility generalVisibility = isPeriod ? Visibility.Collapsed : Visibility.Visible;

            Visibility periodVisibility = isPeriod ? Visibility.Visible : Visibility.Collapsed;

            if (AttendanceColumn.Visibility != generalVisibility)
            {
                StudentsGrid.Items.SortDescriptions.Clear();

                foreach (DataGridColumn column in StudentsGrid.Columns)
                {
                    column.SortDirection = null;
                }
            }

            PeriodPanel.Visibility = periodVisibility;

            AttendanceColumn.Visibility = generalVisibility;
            AbsencesColumn.Visibility = generalVisibility;

            PeriodRatioColumn.Visibility = periodVisibility;
            PeriodAttendanceColumn.Visibility = periodVisibility;
            PeriodAbsencesColumn.Visibility = periodVisibility;
            PeriodOnlineColumn.Visibility = periodVisibility;
        }

        private async Task RefreshStudentsAsync()
        {
            if (DataContext is not GroupListViewModel viewModel)
                return;

            bool isPeriod = StatisticsModeComboBox.SelectedIndex == 1;

            SetStatisticsMode(isPeriod);

            LoadStatusTextBlock.Text = $"Выгрузок: {viewModel.ReportDates.Count} | Групп: {viewModel.Groups.Count}";

            if (GroupComboBox.SelectedItem is not string group)
                return;

            viewModel.SelectedGroup = group;

            try
            {
                if (isPeriod)
                {
                    if (StartDateComboBox.SelectedItem is not DateOnly startDate || EndDateComboBox.SelectedItem is not DateOnly endDate)
                        return;

                    if (startDate >= endDate)
                    {
                        viewModel.Students.Clear();

                        LoadStatusTextBlock.Text = "Начальная дата должна быть раньше конечной";

                        return;
                    }

                    await viewModel.LoadStudentsAsync(startDate, endDate);
                }
                else
                {
                    await viewModel.LoadStudentsAsync();
                }
            }
            catch (Exception ex)
            {
                viewModel.Students.Clear();

                MessageBox.Show(ex.Message, "Ошибка загрузки статистики", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadExcelButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not GroupListViewModel viewModel)
                return;

            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите файлы посещаемости",
                Filter = "Файлы Excel (*.xlsx)|*.xlsx",
                Multiselect = true
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                LoadExcelButton.IsEnabled = false;
                GroupComboBox.IsEnabled = false;

                LoadStatusTextBlock.Text = "Загрузка данных...";

                List<AttendanceDataSource> dataSources = dialog.FileNames.Select(fileName => new AttendanceDataSource(fileName))
                    .ToList();

                await viewModel.LoadGroupsAsync(dataSources);

                SearchTextBox.Clear();

                StatisticsModeComboBox.SelectedIndex = 0;
                SetStatisticsMode(false);

                if (viewModel.ReportDates.Count >= 2)
                {
                    StatisticsPanel.Visibility = Visibility.Visible;

                    StartDateComboBox.SelectedIndex = viewModel.ReportDates.Count - 2;
                    EndDateComboBox.SelectedIndex = viewModel.ReportDates.Count - 1;
                }
                else
                {
                    StatisticsPanel.Visibility = Visibility.Collapsed;
                }

                LoadStatusTextBlock.Text = $"Выгрузок: {viewModel.ReportDates.Count} | Групп: {viewModel.Groups.Count}";
            }
            catch (Exception ex)
            {
                LoadStatusTextBlock.Text = "Ошибка загрузки";

                MessageBox.Show(ex.Message, "Ошибка загрузки файлов", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                LoadExcelButton.IsEnabled = true;
                GroupComboBox.IsEnabled = true;
            }
        }

        private async void StatisticsModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || !LoadExcelButton.IsEnabled)
                return;

            await RefreshStudentsAsync();
        }

        private async void GroupComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || !LoadExcelButton.IsEnabled)
                return;

            if (GroupComboBox.SelectedItem is not string)
                return;

            SearchTextBox.Clear();

            await RefreshStudentsAsync();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			string search = SearchTextBox.Text.Trim();

			if (string.IsNullOrWhiteSpace(search))
			{
				StudentsGrid.Items.Filter = null;
				return;
			}

			StudentsGrid.Items.Filter = item =>
			{
                if (item is not StudentRowViewModel student)
                    return false;

                return student.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) || student.Email.Contains(search, StringComparison.OrdinalIgnoreCase);
            };
		}

        private void StudentsGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = e.Row.GetIndex() + 1;
        }

        private async void PeriodDateComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || !LoadExcelButton.IsEnabled)
                return;

            if (StatisticsModeComboBox.SelectedIndex != 1)
                return;

            await RefreshStudentsAsync();
        }

        private void StudentRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left)
                return;

            if (!LoadExcelButton.IsEnabled)
                return;

            if (sender is not DataGridRow row)
                return;

            if (row.Item is not StudentRowViewModel student)
                return;

            if (DataContext is not GroupListViewModel viewModel)
                return;

            StudentStatisticsPanel.DataContext = viewModel.CreateStudentStatistics(student);

            GroupListPanel.Visibility = Visibility.Collapsed;
            StudentStatisticsPanel.Visibility = Visibility.Visible;
        }

        private void StudentStatisticsPanel_BackRequested(object? sender, EventArgs e)
        {
            StudentStatisticsPanel.Visibility = Visibility.Collapsed;
            GroupListPanel.Visibility = Visibility.Visible;

            StudentStatisticsPanel.DataContext = null;
        }
    }
}
