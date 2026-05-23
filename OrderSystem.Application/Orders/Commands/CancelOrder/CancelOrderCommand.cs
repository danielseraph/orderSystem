// OrderSystem.Application/Orders/Commands/CancelOrder/CancelOrderCommand.cs
namespace OrderSystem.Application.Orders.Commands.CancelOrder;

using Domain.Common;
using MediatR;

public record CancelOrderCommand(
    Guid OrderId,
    Guid RequestedBy,  // CustomerId or MerchantId — for authorization check
    string Reason
) : IRequest<Result>;