// OrderSystem.Domain/Interfaces/Repositories/IWebhookOutboxRepository.cs
namespace OrderSystem.Domain.Interfaces.Repositories;

using Entities;
using Enums;

public interface IWebhookOutboxRepository : IRepository<WebhookOutboxEntry>
{
    /// <summary>
    /// Dequeues a batch of pending webhook entries ready for delivery.
    /// Only returns entries where NextRetryAt <= now.
    /// </summary>
    Task<IReadOnlyList<WebhookOutboxEntry>> DequeuePendingAsync(
        int batchSize, CancellationToken ct = default);

    /// <summary>
    /// Returns all dead-letter entries for ops review.
    /// </summary>
    Task<IReadOnlyList<WebhookOutboxEntry>> GetDeadLetterAsync(
        CancellationToken ct = default);

    /// <summary>
    /// Returns all failed entries for a specific merchant.
    /// </summary>
    Task<IReadOnlyList<WebhookOutboxEntry>> GetFailedByMerchantAsync(
        Guid merchantId, CancellationToken ct = default);
}