using Studance.Core.Interfaces;
using Studance.Core.Models.Mailing;

namespace Studance.Data.Services;

public sealed class ConsoleMailingService : IMailingService
{
    public Task<MailingResult> SendAsync(
        IReadOnlyList<Recipient> recipients,
        IReadOnlyList<string> filePaths)
    {
        ArgumentNullException.ThrowIfNull(recipients);
        ArgumentNullException.ThrowIfNull(filePaths);

        if (recipients.Count == 0)
            throw new ArgumentException("Список получателей пуст.", nameof(recipients));

        if (filePaths.Count == 0)
            throw new ArgumentException("Файлы памяток не выбраны.", nameof(filePaths));

        foreach (string filePath in filePaths)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("Файл памятки не найден.", filePath);
        }

        Console.WriteLine("Начало имитации рассылки.");
        Console.WriteLine($"Получателей: {recipients.Count}");
        Console.WriteLine($"Файлов памяток: {filePaths.Count}");

        foreach (Recipient recipient in recipients)
        {
            Console.WriteLine($"Получатель: {recipient.Type} — {recipient.Value}");

            foreach (string filePath in filePaths)
            {
                Console.WriteLine($"  Файл: {Path.GetFileName(filePath)}");
            }
        }

        Console.WriteLine("Имитация рассылки завершена.");

        return Task.FromResult(new MailingResult
        {
            RecipientCount = recipients.Count,
            FileCount = filePaths.Count,
            Message = "Имитация рассылки успешно завершена."
        });
    }
}