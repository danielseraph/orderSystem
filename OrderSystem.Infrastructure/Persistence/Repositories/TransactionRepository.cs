// OrderSystem.Infrastructure/Persistence/Repositories/TransactionRepository.cs
namespace OrderSystem.Infrastructure.Persistence.Repositories;

using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

public class TransactionRepository : Repository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AppDbContext context) : base(context) { }

    public async Task<Transaction?> GetByReferenceAsync(
        string reference, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ProviderReference == reference, ct);

    public async Task<Transaction?> GetByOrderIdAsync(
        Guid orderId, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.OrderId == orderId, ct);

    public async Task<IReadOnlyList<Transaction>> GetUnreconciledAsync(
        DateOnly date, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Where(t => t.Status == TransactionStatus.Success
                     && !t.IsReconciled
                     && DateOnly.FromDateTime(t.CreatedAt) == date)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Transaction>> GetByStatusAsync(
        TransactionStatus status, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Where(t => t.Status == status)
            .ToListAsync(ct);

    public async Task<Transaction?> GetByIdempotencyKeyAsync(
        string key, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.IdempotencyKey == key, ct);
}