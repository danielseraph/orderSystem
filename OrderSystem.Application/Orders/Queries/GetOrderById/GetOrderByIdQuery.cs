// OrderSystem.Application/Orders/Queries/GetOrderById/GetOrderByIdQuery.cs
namespace OrderSystem.Application.Orders.Queries.GetOrderById;

using Common.DTOs;
using Domain.Common;
using MediatR;

public record GetOrderByIdQuery(Guid OrderId) : IRequest<Result<OrderDto>>;