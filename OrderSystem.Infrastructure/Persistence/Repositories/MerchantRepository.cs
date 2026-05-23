// OrderSystem.Infrastructure/Persistence/Repositories/MerchantRepository.cs
namespace OrderSystem.Infrastructure.Persistence.Repositories;

using Domain.Entities;
using Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

public class MerchantRepository : Repository<Merchant>, IMerchantRepository
{
    public MerchantRepository(AppDbContext context) : base(context) { }

    public async Task<Merchant?> GetByEmailAsync(
        string email, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Email == email, ct);

    public async Task<IReadOnlyList<Merchant>> GetActiveMerchantsAsync(
        CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Where(m => m.IsActive)
            .ToListAsync(ct);
}