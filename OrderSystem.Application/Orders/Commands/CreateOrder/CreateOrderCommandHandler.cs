// OrderSystem.Application/Orders/Commands/CreateOrder/CreateOrderCommandHandler.cs
namespace OrderSystem.Application.Orders.Commands.CreateOrder;

using Common.DTOs;
using Domain.Common;
using Domain.Entities;
using Domain.Interfaces;
using Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

public class CreateOrderCommandHandler
    : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(IUnitOfWork uow, ILogger<CreateOrderCommandHandler> logger)
        => (_uow, _logger) = (uow, logger);

    public async Task<Result<OrderDto>> Handle(
        CreateOrderCommand cmd, CancellationToken ct)
    {
        // Idempotency check — same key returns the same result safely
        var existing = await _uow.Orders.GetByIdempotencyKeyAsync(cmd.IdempotencyKey, ct);
        if (existing is not null)
        {
            _logger.LogInformation(
                "Duplicate request detected for IdempotencyKey {Key}. Returning existing order.",
                cmd.IdempotencyKey);
            return Result<OrderDto>.Success(MapToDto(existing));
        }

        // Verify merchant exists
        var merchant = await _uow.Merchants.GetByIdAsync(cmd.MerchantId, ct);
        if (merchant is null)
            return Result<OrderDto>.Failure("Merchant not found.");

        // Build order items
        var items = cmd.Items.Select(i =>
            OrderItem.Create(
                i.ProductId,
                i.ProductName,
                i.Quantity,
                new Money(i.UnitPrice, i.Currency))
        ).ToList();

        // Create the order — domain entity enforces all invariants
        var order = Order.Create(cmd.CustomerId, cmd.MerchantId, items, cmd.IdempotencyKey);

        await _uow.Orders.AddAsync(order, ct);
        await _uow.CommitAsync(ct);  // domain events dispatched here

        _logger.LogInformation("Order {OrderId} created successfully.", order.Id);
        return Result<OrderDto>.Success(MapToDto(order));
    }

    private static OrderDto MapToDto(Order order) => new(
        order.Id,
        order.CustomerId,
        order.MerchantId,
        order.Status,
        order.TotalAmount.Amount,
        order.TotalAmount.Currency,
        order.IdempotencyKey,
        order.CancellationReason,
        order.Items.Select(i => new OrderItemDto(
            i.Id,
            i.ProductId,
            i.ProductName,
            i.Quantity,
            i.UnitPrice.Amount,
            i.Subtotal.Amount,
            i.UnitPrice.Currency
        )).ToList(),
        order.CreatedAt,
        order.UpdatedAt
    );
}