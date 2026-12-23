using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Studance.Core.Interfaces;
using Studance.Core.Models.Mailing;
using Studance.Data.Parsers;
using Studance.Data.Services;
using Studance.UI.Commands;

namespace Studance.UI.ViewModels;

public sealed class MailingViewModel : INotifyPropertyChanged
{
    private readonly IRecipientParser recipientParser;
    private readonly IMailingService mailingService;
    private readonly List<string> selectedFilePaths = new();

    private IReadOnlyList<Recipient> recipients = Array.Empty<Recipient>();
    private string recipientFileName = "Файл не выбран";
    private string recipientSummary = "Получатели ещё не загружены.";
    private string errorSummary = string.Empty;
    private string resultMessage = "Здесь появится результат после запуска.";
    private bool isSending;

    public MailingViewModel()
        : this(new RecipientParser(), new ConsoleMailingService())
    {
    }

    public MailingViewModel(
        IRecipientParser recipientParser,
        IMailingService mailingService)
    {
        this.recipientParser = recipientParser;
        this.mailingService = mailingService;

        SendCommand = new RelayCommand(
            async () => await SendAsync(),
            () => CanSend);
    }

    public ObservableCollection<string> SelectedFileNames { get; } = new();

    public string RecipientFileName
    {
        get => recipientFileName;
        private set => SetProperty(ref recipientFileName, value);
    }

    public string RecipientSummary
    {
        get => recipientSummary;
        private set => SetProperty(ref recipientSummary, value);
    }

    public string ErrorSummary
    {
        get => errorSummary;
        private set => SetProperty(ref errorSummary, value);
    }

    public string ResultMessage
    {
        get => resultMessage;
        private set => SetProperty(ref resultMessage, value);
    }

    public bool CanSend =>
        !isSending &&
        recipients.Count > 0 &&
        selectedFilePaths.Count > 0;

    public ICommand SendCommand { get; }

    public async Task LoadRecipientsAsync(Stream source, string fileName)
    {
        RecipientParseResult parseResult =
            await recipientParser.ParseAsync(source);

        recipients = parseResult.Recipients;

        RecipientFileName = fileName;
        RecipientSummary = $"Получателей найдено: {recipients.Count}.";

        ErrorSummary = parseResult.Errors.Count == 0
            ? "Ошибок при проверке нет."
            : string.Join(
                Environment.NewLine,
                parseResult.Errors.Select(error =>
                    $"Строка {error.LineNumber}: {error.Value} — {error.Message}"));

        ResultMessage = "Список получателей загружен.";
        NotifyCanSendChanged();
    }

    public void AddFiles(IEnumerable<string> filePaths)
    {
        foreach (string filePath in filePaths)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                continue;

            if (selectedFilePaths.Contains(
                filePath,
                StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            selectedFilePaths.Add(filePath);
            SelectedFileNames.Add(Path.GetFileName(filePath));
        }

        ResultMessage = $"Выбрано файлов памяток: {selectedFilePaths.Count}.";
        NotifyCanSendChanged();
    }

    private async Task SendAsync()
    {
        if (!CanSend)
            return;

        isSending = true;
        ResultMessage = "Выполняется обработка рассылки...";
        NotifyCanSendChanged();

        try
        {
            MailingResult result = await mailingService.SendAsync(
                recipients,
                selectedFilePaths);

            ResultMessage =
                $"{result.Message}{Environment.NewLine}" +
                $"Получателей: {result.RecipientCount}{Environment.NewLine}" +
                $"Файлов памяток: {result.FileCount}";
        }
        catch (Exception exception)
        {
            ResultMessage =
                $"Не удалось выполнить рассылку: {exception.Message}";
        }
        finally
        {
            isSending = false;
            NotifyCanSendChanged();
        }
    }

    private void NotifyCanSendChanged()
    {
        OnPropertyChanged(nameof(CanSend));
        CommandManager.InvalidateRequerySuggested();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    private void SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        OnPropertyChanged(propertyName);
    }
}