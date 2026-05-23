// OrderSystem.Domain/Interfaces/IUnitOfWork.cs
namespace OrderSystem.Domain.Interfaces;

using Repositories;

public interface IUnitOfWork : IDisposable
{
    IOrderRepository Orders { get; }
    ITransactionRepository Transactions { get; }
    IWebhookOutboxRepository WebhookOutbox { get; }
    IMerchantRepository Merchants { get; }

    /// <summary>
    /// Persists all changes across all repositories in a single
    /// atomic database transaction. Also dispatches domain events
    /// raised by entities before committing.
    /// </summary>
    Task<int> CommitAsync(CancellationToken ct = default);

    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    Task RollbackAsync(CancellationToken ct = default);
}