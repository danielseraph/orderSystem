// OrderSystem.Application/Common/DTOs/OrderDto.cs
namespace OrderSystem.Application.Common.DTOs;

using OrderSystem.Domain.Enums;

public record OrderDto(
    Guid Id,
    Guid CustomerId,
    Guid MerchantId,
    OrderStatus Status,
    decimal TotalAmount,
    string Currency,
    string IdempotencyKey,
    string? CancellationReason,
    List<OrderItemDto> Items,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    string Currency
);