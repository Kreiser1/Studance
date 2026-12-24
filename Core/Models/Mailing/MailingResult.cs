namespace Studance.Core.Models.Mailing;

public sealed class MailingResult
{
    public required bool Success { get; init; }
    public required int RecipientCount { get; init; }
    public required int FileCount { get; init; }
    public required string Message { get; init; }
    public required IReadOnlyList<MailingFileResult> Results { get; init; }
}
