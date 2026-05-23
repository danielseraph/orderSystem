// OrderSystem.Infrastructure/Persistence/Repositories/OrderRepository.cs
namespace OrderSystem.Infrastructure.Persistence.Repositories;

using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    public async Task<Order?> GetByIdempotencyKeyAsync(
        string key, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdempotencyKey == key, ct);

    public async Task<Order?> GetWithItemsAsync(
        Guid id, CancellationToken ct = default)
        => await _dbSet
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        Guid customerId, int page, int pageSize, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Order>> GetByMerchantIdAsync(
        Guid merchantId, OrderStatus? status = null, CancellationToken ct = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(o => o.MerchantId == merchantId);

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return await query
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Order>> GetPendingOrdersOlderThanAsync(
        TimeSpan age, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Where(o => o.Status == OrderStatus.Pending
                     && o.CreatedAt < DateTime.UtcNow.Subtract(age))
            .ToListAsync(ct);
}