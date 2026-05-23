// OrderSystem.Infrastructure/Persistence/UnitOfWork.cs
namespace OrderSystem.Infrastructure.Persistence;

using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly ILogger<UnitOfWork> _logger;

    private IOrderRepository? _orders;
    private ITransactionRepository? _transactions;
    private IWebhookOutboxRepository? _webhookOutbox;
    private IMerchantRepository? _merchants;

    public UnitOfWork(AppDbContext context, ILogger<UnitOfWork> logger)
        => (_context, _logger) = (context, logger);

    // Lazy init — all repos share the same DbContext instance
    public IOrderRepository Orders
        => _orders ??= new OrderRepository(_context);

    public ITransactionRepository Transactions
        => _transactions ??= new TransactionRepository(_context);

    public IWebhookOutboxRepository WebhookOutbox
        => _webhookOutbox ??= new WebhookOutboxRepository(_context);

    public IMerchantRepository Merchants
        => _merchants ??= new MerchantRepository(_context);

    public async Task<int> CommitAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during CommitAsync. Rolling back.");
            await RollbackAsync(ct);
            throw;
        }
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        // Detach all tracked entities — effectively rolls back in-memory changes
        foreach (var entry in _context.ChangeTracker.Entries())
            entry.State = Microsoft.EntityFrameworkCore.EntityState.Detached;

        await Task.CompletedTask;
    }

    public void Dispose() => _context.Dispose();
}