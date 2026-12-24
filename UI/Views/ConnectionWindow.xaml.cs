using System.Net.Http;
using System.Windows;
using Studance.Data.Services;
using Studance.UI.Services;

namespace Studance.UI.Views;

public partial class ConnectionWindow : Window
{
    private readonly TelegramConnectionSettingsStore settingsStore;

    public ConnectionWindow(ConnectionSettings? initialSettings = null)
    {
        InitializeComponent();

        settingsStore = new TelegramConnectionSettingsStore();

        if (initialSettings is not null)
        {
            ApiUrlTextBox.Text = initialSettings.ApiUrl;
            ApiKeyPasswordBox.Password = initialSettings.ApiKey;
        }
    }

    private async void ConnectButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        string apiUrl = ApiUrlTextBox.Text.Trim();
        string apiKey = ApiKeyPasswordBox.Password;

        if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
            uri.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrWhiteSpace(uri.Host))
        {
            StatusTextBlock.Text = "Укажите корректный HTTP-адрес API.";
            return;
        }

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            StatusTextBlock.Text = "Введите API-ключ.";
            return;
        }

        if (!apiUrl.EndsWith('/'))
            apiUrl += "/";

        ConnectButton.IsEnabled = false;
        StatusTextBlock.Text = "Проверка подключения...";

        try
        {
            using HttpClient httpClient = new()
            {
                BaseAddress = new Uri(apiUrl),
                Timeout = TimeSpan.FromSeconds(15)
            };

            TelegramMailingService mailingService = new(
                httpClient,
                apiKey);

            IReadOnlyList<Studance.Core.Models.Mailing.TelegramGroup> groups =
                await mailingService.GetGroupsAsync();

            settingsStore.Save(apiUrl, apiKey);

            StatusTextBlock.Text =
                $"Подключение успешно. Получено групп: {groups.Count}.";

            MessageBox.Show(
                $"Подключение успешно.{Environment.NewLine}Зарегистрировано групп: {groups.Count}.{Environment.NewLine}Настройки сохранены в зашифрованном виде.",
                "Подключение",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
        }
        catch (Exception exception)
        {
            StatusTextBlock.Text =
                $"Не удалось подключиться: {exception.Message}";
        }
        finally
        {
            ConnectButton.IsEnabled = true;
        }
    }
}
