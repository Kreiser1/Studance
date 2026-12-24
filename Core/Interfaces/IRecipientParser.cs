using Studance.Core.Models.Mailing;

namespace Studance.Core.Interfaces;

public interface IRecipientParser
{
    Task<RecipientParseResult> ParseAsync(Stream source);
}