namespace Studance.Core.Models.Mailing;

public sealed class RecipientParseResult
{
    public required IReadOnlyList<Recipient> Recipients { get; init; }
    public required IReadOnlyList<RecipientParseError> Errors { get; init; }
}

public sealed class RecipientParseError
{
    public required int LineNumber { get; init; }
    public required string Value { get; init; }
    public required string Message { get; init; }
}