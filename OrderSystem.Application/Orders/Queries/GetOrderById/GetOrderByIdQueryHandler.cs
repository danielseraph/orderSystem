// OrderSystem.Application/Orders/Queries/GetOrderById/GetOrderByIdQueryHandler.cs
namespace OrderSystem.Application.Orders.Queries.GetOrderById;

using Common.DTOs;
using Domain.Common;
using Domain.Interfaces;
using MediatR;

public class GetOrderByIdQueryHandler
    : IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
{
    private readonly IUnitOfWork _uow;

    public GetOrderByIdQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery query, CancellationToken ct)
    {
        var order = await _uow.Orders.GetWithItemsAsync(query.OrderId, ct);
        if (order is null)
            return Result<OrderDto>.Failure("Order not found.");

        return Result<OrderDto>.Success(new OrderDto(
            order.Id,
            order.CustomerId,
            order.MerchantId,
            order.Status,
            order.TotalAmount.Amount,
            order.TotalAmount.Currency,
            order.IdempotencyKey,
            order.CancellationReason,
            order.Items.Select(i => new OrderItemDto(
                i.Id, i.ProductId, i.ProductName,
                i.Quantity, i.UnitPrice.Amount,
                i.Subtotal.Amount, i.UnitPrice.Currency
            )).ToList(),
            order.CreatedAt,
            order.UpdatedAt
        ));
    }
}