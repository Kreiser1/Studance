using Studance.Core.Models.Mailing;
using Studance.Data.Services;

namespace Studance.Data.Tests;

public sealed class ConsoleMailingServiceTests
{
    private readonly ConsoleMailingService _service = new();

    [Fact]
    public async Task SendAsync_ValidData_ReturnsSuccessfulResult()
    {
        string filePath = Path.GetTempFileName();

        try
        {
            List<Recipient> recipients =
            [
                new Recipient
                {
                    Value = "ivan_petrov",
                    Type = RecipientType.TelegramUsername
                },
                new Recipient
                {
                    Value = "+79991234567",
                    Type = RecipientType.PhoneNumber
                }
            ];

            List<string> filePaths = [filePath];

            MailingResult result = await _service.SendAsync(
                recipients,
                filePaths);

            Assert.Equal(2, result.RecipientCount);
            Assert.Equal(1, result.FileCount);
            Assert.Equal(
                "Имитация рассылки успешно завершена.",
                result.Message);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task SendAsync_EmptyRecipients_ThrowsArgumentException()
    {
        List<string> filePaths = [Path.GetTempFileName()];

        try
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.SendAsync([], filePaths));
        }
        finally
        {
            File.Delete(filePaths[0]);
        }
    }

    [Fact]
    public async Task SendAsync_EmptyFiles_ThrowsArgumentException()
    {
        List<Recipient> recipients =
        [
            new Recipient
            {
                Value = "ivan_petrov",
                Type = RecipientType.TelegramUsername
            }
        ];

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SendAsync(recipients, []));
    }

    [Fact]
    public async Task SendAsync_MissingFile_ThrowsFileNotFoundException()
    {
        List<Recipient> recipients =
        [
            new Recipient
            {
                Value = "ivan_petrov",
                Type = RecipientType.TelegramUsername
            }
        ];

        List<string> filePaths =
        [
            Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}.pdf")
        ];

        await Assert.ThrowsAsync<FileNotFoundException>(
            () => _service.SendAsync(recipients, filePaths));
    }
}