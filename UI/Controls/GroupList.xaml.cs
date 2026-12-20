using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Studance.Data.ExcelDataSourses;
using Studance.UI.ViewModels;
using Studance.Core.Models;

namespace Studance.UI.Controls
{
	public partial class GroupList : UserControl
	{
		public GroupList()
		{
			InitializeComponent();
		}

		private async void LoadExcelButton_Click(object sender, RoutedEventArgs e)
		{
			if (DataContext is not GroupListViewModel viewModel)
				return;

			OpenFileDialog dialog = new OpenFileDialog
			{
				Title = "Выберите файл посещаемости",
				Filter = "Файлы Excel (*.xlsx)|*.xlsx"
			};

			if (dialog.ShowDialog() != true)
				return;

			try
			{
				LoadExcelButton.IsEnabled = false;
				GroupComboBox.IsEnabled = false;
                LoadStatusTextBlock.Text = "Загрузка данных...";

                AttendanceDataSource dataSource = new AttendanceDataSource(dialog.FileName);

				await viewModel.LoadGroupsAsync(dataSource);
                LoadStatusTextBlock.Text = $"Загружено групп: {viewModel.Groups.Count}";
            }
			catch (Exception ex)
			{
                LoadStatusTextBlock.Text = "Ошибка загрузки файла";
                MessageBox.Show(ex.Message, "Ошибка загрузки файла", MessageBoxButton.OK, MessageBoxImage.Error);
			}
			finally
			{
				LoadExcelButton.IsEnabled = true;
				GroupComboBox.IsEnabled = true;
			}
		}

		private async void GroupComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (DataContext is not GroupListViewModel viewModel)
				return;

			if (GroupComboBox.SelectedItem is not string group)
				return;

			try
			{
                SearchTextBox.Clear();

                viewModel.SelectedGroup = group;
				await viewModel.LoadStudentsAsync();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка загрузки студентов", MessageBoxButton.OK, MessageBoxImage.Error);
			}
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
				if (item is not Student student)
					return false;

				string fullName = $"{student.LastName} {student.FirstName} {student.MiddleName}";

				return fullName.Contains(search, StringComparison.OrdinalIgnoreCase) || student.Email.Contains(search, StringComparison.OrdinalIgnoreCase);
			};
		}

        private void StudentsGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = e.Row.GetIndex() + 1;
        }

        private void GroupComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.Template?.FindName("DropDownBorder", comboBox) is Border border)
                border.Effect = null;
        }
    }
}
