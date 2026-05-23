// OrderSystem.Application/Orders/Commands/CreateOrder/CreateOrderCommand.cs
namespace OrderSystem.Application.Orders.Commands.CreateOrder;

using Common.DTOs;
using Domain.Common;
using MediatR;

public record CreateOrderCommand(
    Guid CustomerId,
    Guid MerchantId,
    List<CreateOrderItemDto> Items,
    string IdempotencyKey
) : IRequest<Result<OrderDto>>;

public record CreateOrderItemDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string Currency
);