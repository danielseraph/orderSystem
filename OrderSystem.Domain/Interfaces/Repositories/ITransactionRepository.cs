// OrderSystem.Domain/Interfaces/Repositories/ITransactionRepository.cs
namespace OrderSystem.Domain.Interfaces.Repositories;

using Entities;
using Enums;

public interface ITransactionRepository : IRepository<Transaction>
{
    /// <summary>
    /// Finds a transaction by the provider reference (e.g. Paystack reference).
    /// This is the primary lookup when a webhook arrives.
    /// </summary>
    Task<Transaction?> GetByReferenceAsync(
        string reference, CancellationToken ct = default);

    /// <summary>
    /// Finds the transaction linked to a specific order.
    /// </summary>
    Task<Transaction?> GetByOrderIdAsync(
        Guid orderId, CancellationToken ct = default);

    /// <summary>
    /// Returns successful transactions for a specific date that
    /// have not yet been reconciled against the provider's settlement.
    /// </summary>
    Task<IReadOnlyList<Transaction>> GetUnreconciledAsync(
        DateOnly date, CancellationToken ct = default);

    /// <summary>
    /// Returns transactions filtered by status.
    /// </summary>
    Task<IReadOnlyList<Transaction>> GetByStatusAsync(
        TransactionStatus status, CancellationToken ct = default);

    /// <summary>
    /// Checks if a transaction already exists for the given idempotency key.
    /// </summary>
    Task<Transaction?> GetByIdempotencyKeyAsync(
        string key, CancellationToken ct = default);
}