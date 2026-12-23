namespace Studance.Core.Models.Mailing;

public sealed class MailingResult
{
    public required int RecipientCount { get; init; }
    public required int FileCount { get; init; }
    public required string Message { get; init; }
}