// OrderSystem.Infrastructure/Persistence/Repositories/WebhookOutboxRepository.cs
namespace OrderSystem.Infrastructure.Persistence.Repositories;

using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

public class WebhookOutboxRepository : Repository<WebhookOutboxEntry>, IWebhookOutboxRepository
{
    public WebhookOutboxRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<WebhookOutboxEntry>> DequeuePendingAsync(
        int batchSize, CancellationToken ct = default)
        => await _dbSet
            .Where(w => (w.Status == WebhookStatus.Pending || w.Status == WebhookStatus.Failed)
                     && w.NextRetryAt <= DateTime.UtcNow)
            .OrderBy(w => w.NextRetryAt)
            .Take(batchSize)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<WebhookOutboxEntry>> GetDeadLetterAsync(
        CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Where(w => w.Status == WebhookStatus.DeadLetter)
            .OrderByDescending(w => w.UpdatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<WebhookOutboxEntry>> GetFailedByMerchantAsync(
        Guid merchantId, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Where(w => w.MerchantId == merchantId
                     && w.Status == WebhookStatus.Failed)
            .OrderByDescending(w => w.UpdatedAt)
            .ToListAsync(ct);
}