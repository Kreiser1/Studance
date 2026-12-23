using Studance.Core.Models.Mailing;

namespace Studance.Core.Interfaces;

public interface IMailingService
{
    Task<MailingResult> SendAsync(
        IReadOnlyList<Recipient> recipients,
        IReadOnlyList<string> filePaths);
}