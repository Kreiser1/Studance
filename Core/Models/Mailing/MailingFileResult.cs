namespace Studance.Core.Models.Mailing;

public sealed class MailingFileResult
{
    public required long ChatId { get; init; }
    public required string FileName { get; init; }
    public required bool Success { get; init; }
    public string? Error { get; init; }
}
