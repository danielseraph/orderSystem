namespace OrderSystem.Domain.Interfaces.Repositories;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OrderSystem.Domain.Entities;

public interface IMerchantRepository : IRepository<Merchant>
{
    /// <summary>
    /// Finds a merchant by their email address.
    /// </summary>
    Task<Merchant?> GetByEmailAsync(
        string email, CancellationToken ct = default);

    /// <summary>
    /// Returns all active merchants.
    /// </summary>
    Task<IReadOnlyList<Merchant>> GetActiveMerchantsAsync(
        CancellationToken ct = default);
}