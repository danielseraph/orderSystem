// OrderSystem.Domain/Interfaces/Repositories/IOrderRepository.cs
namespace OrderSystem.Domain.Interfaces.Repositories;

using Entities;
using Enums;

public interface IOrderRepository : IRepository<Order>
{
    /// <summary>
    /// Finds an order by its idempotency key.
    /// Used to safely handle duplicate requests.
    /// </summary>
    Task<Order?> GetByIdempotencyKeyAsync(
        string key, CancellationToken ct = default);

    /// <summary>
    /// Loads an order with its full list of items eagerly included.
    /// </summary>
    Task<Order?> GetWithItemsAsync(
        Guid id, CancellationToken ct = default);

    /// <summary>
    /// Returns paginated orders for a specific customer.
    /// </summary>
    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        Guid customerId, int page, int pageSize, CancellationToken ct = default);

    /// <summary>
    /// Returns all orders for a merchant, optionally filtered by status.
    /// </summary>
    Task<IReadOnlyList<Order>> GetByMerchantIdAsync(
        Guid merchantId, OrderStatus? status = null, CancellationToken ct = default);

    /// <summary>
    /// Returns pending orders older than the given age — used by the
    /// expiry worker to auto-cancel stale orders.
    /// </summary>
    Task<IReadOnlyList<Order>> GetPendingOrdersOlderThanAsync(
        TimeSpan age, CancellationToken ct = default);
}