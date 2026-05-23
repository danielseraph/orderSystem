// OrderSystem.Application/Orders/Queries/GetOrdersByMerchant/GetOrdersByMerchantQuery.cs
namespace OrderSystem.Application.Orders.Queries.GetOrdersByMerchant;

using Common.DTOs;
using Domain.Common;
using Domain.Enums;
using MediatR;

public record GetOrdersByMerchantQuery(
    Guid MerchantId,
    OrderStatus? Status = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<List<OrderDto>>>;