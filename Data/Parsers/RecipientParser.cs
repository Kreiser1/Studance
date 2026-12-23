using System.Text.RegularExpressions;
using Studance.Core.Interfaces;
using Studance.Core.Models.Mailing;

namespace Studance.Data.Parsers;

public sealed class RecipientParser : IRecipientParser
{
    public async Task<RecipientParseResult> ParseAsync(Stream source)
    {
        ArgumentNullException.ThrowIfNull(source);

        List<Recipient> recipients = new();
        List<RecipientParseError> errors = new();
        HashSet<string> uniqueRecipients = new(StringComparer.OrdinalIgnoreCase);

        using StreamReader reader = new(source, leaveOpen: true);

        int lineNumber = 0;
        string? line;

        while ((line = await reader.ReadLineAsync()) is not null)
        {
            lineNumber++;

            string value = line.Trim();

            if (string.IsNullOrWhiteSpace(value))
                continue;

            Recipient? recipient = ParseRecipient(value);

            if (recipient is null)
            {
                errors.Add(new RecipientParseError
                {
                    LineNumber = lineNumber,
                    Value = value,
                    Message = "Некорректный username или номер телефона."
                });

                continue;
            }

            string uniqueKey = $"{recipient.Type}:{recipient.Value}";

            if (!uniqueRecipients.Add(uniqueKey))
                continue;

            recipients.Add(recipient);
        }

        return new RecipientParseResult
        {
            Recipients = recipients,
            Errors = errors
        };
    }

    private static Recipient? ParseRecipient(string value)
    {
        if (value.StartsWith('+'))
        {
            string phone = value[1..];

            if (!Regex.IsMatch(phone, @"^\d{8,15}$"))
                return null;

            return new Recipient
            {
                Value = value,
                Type = RecipientType.PhoneNumber
            };
        }

        string username = value.StartsWith('@') ? value[1..] : value;

        if (!Regex.IsMatch(username, @"^[A-Za-z][A-Za-z0-9_]{4,31}$"))
            return null;

        return new Recipient
        {
            Value = username,
            Type = RecipientType.TelegramUsername
        };
    }
}