using Studance.Core.Models.Mailing;

namespace Studance.Core.Interfaces;

public interface IMailingService
{
    Task<IReadOnlyList<TelegramGroup>> GetGroupsAsync(
        CancellationToken cancellationToken = default);

    Task<MailingResult> SendAsync(
        IReadOnlyList<TelegramGroup> groups,
        IReadOnlyList<string> filePaths,
        CancellationToken cancellationToken = default);
}
