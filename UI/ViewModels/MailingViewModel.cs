using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Studance.Core.Interfaces;
using Studance.Core.Models.Mailing;
using Studance.UI.Commands;

namespace Studance.UI.ViewModels;

public sealed class MailingViewModel : INotifyPropertyChanged
{
    private readonly IMailingService? mailingService;
    private readonly List<string> selectedFilePaths = new();

    private string groupSummary = "Группы ещё не загружены.";
    private string errorSummary = string.Empty;
    private string resultMessage = "Здесь появится результат после рассылки.";
    private bool isLoadingGroups;
    private bool isSending;

    public MailingViewModel(
        IMailingService? mailingService,
        string initialError = "")
    {
        this.mailingService = mailingService;
        ErrorSummary = initialError;

        SendCommand = new RelayCommand(
            async () => await SendAsync(),
            () => CanSend);
    }

    public ObservableCollection<MailingGroupViewModel> Groups { get; } = new();

    public ObservableCollection<string> SelectedFileNames { get; } = new();

    public string GroupSummary
    {
        get => groupSummary;
        private set => SetProperty(ref groupSummary, value);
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

    public bool IsLoadingGroups
    {
        get => isLoadingGroups;
        private set
        {
            if (!SetProperty(ref isLoadingGroups, value))
                return;

            NotifyCanSendChanged();
        }
    }

    public bool IsSending
    {
        get => isSending;
        private set
        {
            if (!SetProperty(ref isSending, value))
                return;

            OnPropertyChanged(nameof(CanSend));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public bool CanSend =>
        mailingService is not null &&
        !IsLoadingGroups &&
        !IsSending &&
        Groups.Any(group => group.IsSelected) &&
        selectedFilePaths.Count > 0;

    public ICommand SendCommand { get; }

    public async Task LoadGroupsAsync()
    {
        if (mailingService is null)
            return;

        IsLoadingGroups = true;
        ErrorSummary = string.Empty;
        GroupSummary = "Загрузка зарегистрированных групп...";
        Groups.Clear();
        NotifyCanSendChanged();

        try
        {
            IReadOnlyList<TelegramGroup> groups =
                await mailingService.GetGroupsAsync();

            foreach (TelegramGroup group in groups)
            {
                Groups.Add(new MailingGroupViewModel(
                    group,
                    NotifyCanSendChanged));
            }

            GroupSummary = groups.Count == 0
                ? "Бот пока не зарегистрировал ни одной группы."
                : $"Зарегистрировано групп: {groups.Count}.";

            ResultMessage = "Список групп обновлён.";
        }
        catch (Exception exception)
        {
            GroupSummary = "Не удалось загрузить список групп.";
            ErrorSummary = exception.Message;
        }
        finally
        {
            IsLoadingGroups = false;
            NotifyCanSendChanged();
        }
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

        ResultMessage = $"Выбрано файлов: {selectedFilePaths.Count}.";
        NotifyCanSendChanged();
    }

    private async Task SendAsync()
    {
        if (!CanSend || mailingService is null)
            return;

        IsSending = true;
        ErrorSummary = string.Empty;
        ResultMessage = "Выполняется отправка документов...";

        try
        {
            TelegramGroup[] selectedGroups = Groups
                .Where(group => group.IsSelected)
                .Select(group => group.Group)
                .ToArray();

            MailingResult result = await mailingService.SendAsync(
                selectedGroups,
                selectedFilePaths);

            List<string> details = new();

            foreach (MailingFileResult item in result.Results)
            {
                string groupName = Groups
                    .FirstOrDefault(group => group.Group.ChatId == item.ChatId)
                    ?.DisplayName ?? item.ChatId.ToString();

                string status = item.Success
                    ? "Отправлено"
                    : $"Ошибка: {item.Error ?? "неизвестная ошибка"}";

                details.Add($"{groupName} — {item.FileName}: {status}");
            }

            ResultMessage =
                $"{result.Message}{Environment.NewLine}" +
                $"Групп: {result.RecipientCount}{Environment.NewLine}" +
                $"Файлов: {result.FileCount}" +
                (details.Count > 0
                    ? $"{Environment.NewLine}{Environment.NewLine}{string.Join(Environment.NewLine, details)}"
                    : string.Empty);
        }
        catch (Exception exception)
        {
            ErrorSummary = $"Не удалось выполнить рассылку: {exception.Message}";
            ResultMessage = "Рассылка не завершена.";
        }
        finally
        {
            IsSending = false;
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

    private bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}

public sealed class MailingGroupViewModel : INotifyPropertyChanged
{
    private readonly Action selectionChanged;
    private bool isSelected;

    public MailingGroupViewModel(
        TelegramGroup group,
        Action selectionChanged)
    {
        Group = group;
        this.selectionChanged = selectionChanged;
    }

    public TelegramGroup Group { get; }

    public string DisplayName =>
        string.Equals(
            Group.GroupName,
            Group.ChatTitle,
            StringComparison.OrdinalIgnoreCase)
            ? Group.GroupName
            : $"{Group.GroupName} ({Group.ChatTitle})";

    public bool IsSelected
    {
        get => isSelected;
        set
        {
            if (!SetProperty(ref isSelected, value))
                return;

            selectionChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    private bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
