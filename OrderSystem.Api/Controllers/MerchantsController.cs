// OrderSystem.API/Controllers/MerchantsController.cs
namespace OrderSystem.API.Controllers;

using Application.Orders.Commands.CreateOrder;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Models;
using Models.Requests;

[ApiController]
[Route("api/v1/merchants")]
public class MerchantsController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<MerchantsController> _logger;

    public MerchantsController(IUnitOfWork uow, ILogger<MerchantsController> logger)
        => (_uow, _logger) = (uow, logger);

    [HttpPost]
    public async Task<IActionResult> CreateMerchant(
        [FromBody] CreateMerchantRequest req,
        CancellationToken ct)
    {
        // Check if merchant already exists
        var existing = await _uow.Merchants.GetByEmailAsync(req.Email, ct);
        if (existing is not null)
            return Conflict(ApiResponse.Fail("A merchant with this email already exists."));

        var merchant = Merchant.Create(req.Name, req.Email, req.WebhookUrl);
        await _uow.Merchants.AddAsync(merchant, ct);
        await _uow.CommitAsync(ct);

        _logger.LogInformation("Merchant {MerchantId} created.", merchant.Id);

        return CreatedAtAction(nameof(GetMerchant),
            new { id = merchant.Id },
            ApiResponse<object>.Success(new
            {
                merchant.Id,
                merchant.Name,
                merchant.Email,
                merchant.WebhookUrl,
                merchant.WebhookSecret,
                merchant.CreatedAt
            }, "Merchant created successfully."));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetMerchant(Guid id, CancellationToken ct)
    {
        var merchant = await _uow.Merchants.GetByIdAsync(id, ct);
        if (merchant is null)
            return NotFound(ApiResponse.Fail("Merchant not found."));

        return Ok(ApiResponse<object>.Success(new
        {
            merchant.Id,
            merchant.Name,
            merchant.Email,
            merchant.WebhookUrl,
            merchant.IsActive,
            merchant.CreatedAt
        }));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllMerchants(CancellationToken ct)
    {
        var merchants = await _uow.Merchants.GetActiveMerchantsAsync(ct);
        return Ok(ApiResponse<object>.Success(merchants.Select(m => new
        {
            m.Id,
            m.Name,
            m.Email,
            m.WebhookUrl,
            m.IsActive,
            m.CreatedAt
        })));
    }
}