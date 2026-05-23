// OrderSystem.Application/Orders/Queries/GetOrdersByMerchant/GetOrdersByMerchantQueryHandler.cs
namespace OrderSystem.Application.Orders.Queries.GetOrdersByMerchant;

using Common.DTOs;
using Domain.Common;
using Domain.Interfaces;
using MediatR;

public class GetOrdersByMerchantQueryHandler
    : IRequestHandler<GetOrdersByMerchantQuery, Result<List<OrderDto>>>
{
    private readonly IUnitOfWork _uow;

    public GetOrdersByMerchantQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Result<List<OrderDto>>> Handle(
        GetOrdersByMerchantQuery query, CancellationToken ct)
    {
        var orders = await _uow.Orders.GetByMerchantIdAsync(
            query.MerchantId, query.Status, ct);

        var dtos = orders.Select(order => new OrderDto(
            order.Id, order.CustomerId, order.MerchantId,
            order.Status, order.TotalAmount.Amount, order.TotalAmount.Currency,
            order.IdempotencyKey, order.CancellationReason,
            new List<OrderItemDto>(),  // items not loaded in list view
            order.CreatedAt, order.UpdatedAt
        )).ToList();

        return Result<List<OrderDto>>.Success(dtos);
    }
}