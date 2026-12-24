namespace Studance.Core.Models.Mailing;

public sealed class Recipient
{
    public required string Value { get; set; }
    public required RecipientType Type { get; set; }
}