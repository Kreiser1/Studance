namespace Studance.Core.Models.Mailing;

public sealed class TelegramGroup
{
    public required long ChatId { get; init; }
    public required string GroupName { get; init; }
    public required string ChatTitle { get; init; }
}
