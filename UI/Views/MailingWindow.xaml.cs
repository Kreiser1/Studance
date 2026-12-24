using Microsoft.Win32;
using System.Net.Http;
using System.Windows;
using Studance.Data.Services;
using Studance.UI.Services;
using Studance.UI.ViewModels;

namespace Studance.UI.Views;

public partial class MailingWindow : Window
{
    private MailingViewModel viewModel;
    private HttpClient? httpClient;
    private readonly TelegramConnectionSettingsStore settingsStore;

    public MailingWindow()
    {
        InitializeComponent();

        settingsStore = new TelegramConnectionSettingsStore();

        viewModel = new MailingViewModel(
            null,
            "Подключение к Telegram API не настроено.");

        DataContext = viewModel;

        Loaded += MailingWindow_Loaded;
        Closed += MailingWindow_Closed;
    }

    private async void MailingWindow_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        ConnectionSettings? settings = null;

        try
        {
            settings = settingsStore.Load();
        }
        catch (Exception exception)
        {
            viewModel = new MailingViewModel(
                null,
                $"Не удалось прочитать сохранённые настройки: {exception.Message}");

            DataContext = viewModel;
        }

        if (settings is null)
        {
            await OpenConnectionSettingsAsync();
            return;
        }

        await ConnectAsync(settings);
    }

    private async Task OpenConnectionSettingsAsync()
    {
        ConnectionSettings? settings = null;

        try
        {
            settings = settingsStore.Load();
        }

        catch (Exception exception)
        {
            MessageBox.Show(
                $"Не удалось прочитать сохранённые настройки: {exception.Message}",
                "Ошибка настроек",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        ConnectionWindow connectionWindow = new(settings)
        {
            Owner = this
        };

        if (connectionWindow.ShowDialog() != true)
            return;

        try
        {
            ConnectionSettings? savedSettings = settingsStore.Load();

            if (savedSettings is null)
            {
                viewModel = new MailingViewModel(
                    null,
                    "Настройки подключения не найдены.");

                DataContext = viewModel;
                return;
            }

            await ConnectAsync(savedSettings);
        }
        catch (Exception exception)
        {
            viewModel = new MailingViewModel(
                null,
                $"Не удалось загрузить настройки подключения: {exception.Message}");

            DataContext = viewModel;
        }
    }

    private async Task ConnectAsync(ConnectionSettings settings)
    {
        httpClient?.Dispose();
        httpClient = null;

        try
        {
            httpClient = new HttpClient
            {
                BaseAddress = new Uri(settings.ApiUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };

            TelegramMailingService mailingService = new(
                httpClient,
                settings.ApiKey);

            viewModel = new MailingViewModel(mailingService);
            DataContext = viewModel;

            await viewModel.LoadGroupsAsync();
        }
        catch (Exception exception)
        {
            httpClient?.Dispose();
            httpClient = null;

            viewModel = new MailingViewModel(
                null,
                $"Не удалось подключиться к Telegram API: {exception.Message}");

            DataContext = viewModel;
        }
    }

    private void MailingWindow_Closed(
        object? sender,
        EventArgs e)
    {
        httpClient?.Dispose();
    }

    private async void RefreshGroups_Click(
        object sender,
        RoutedEventArgs e)
    {
        await viewModel.LoadGroupsAsync();
    }

    private async void ConfigureConnection_Click(
        object sender,
        RoutedEventArgs e)
    {
        await OpenConnectionSettingsAsync();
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