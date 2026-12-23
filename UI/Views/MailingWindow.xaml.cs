using Microsoft.Win32;
using System.IO;
using System.Windows;
using Studance.UI.ViewModels;

namespace Studance.UI.Views;

public partial class MailingWindow : Window
{
    private readonly MailingViewModel viewModel;

    public MailingWindow()
    {
        InitializeComponent();

        viewModel = new MailingViewModel();
        DataContext = viewModel;
    }

    private async void SelectRecipients_Click(
        object sender,
        RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Title = "Выберите список получателей",
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            Multiselect = false
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            await using FileStream stream = File.OpenRead(dialog.FileName);

            await viewModel.LoadRecipientsAsync(
                stream,
                Path.GetFileName(dialog.FileName));
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Не удалось прочитать список получателей: {exception.Message}",
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void SelectMemoFiles_Click(
        object sender,
        RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            Title = "Выберите файлы памяток",
            Filter = "Все файлы (*.*)|*.*",
            Multiselect = true
        };

        if (dialog.ShowDialog() != true)
            return;

        viewModel.AddFiles(dialog.FileNames);
    }
}