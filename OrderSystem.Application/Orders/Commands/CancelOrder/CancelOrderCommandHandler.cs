// OrderSystem.Application/Orders/Commands/CancelOrder/CancelOrderCommandHandler.cs
namespace OrderSystem.Application.Orders.Commands.CancelOrder;

using Domain.Common;
using Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

public class CancelOrderCommandHandler
    : IRequestHandler<CancelOrderCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CancelOrderCommandHandler> _logger;

    public CancelOrderCommandHandler(IUnitOfWork uow, ILogger<CancelOrderCommandHandler> logger)
        => (_uow, _logger) = (uow, logger);

    public async Task<Result> Handle(CancelOrderCommand cmd, CancellationToken ct)
    {
        var order = await _uow.Orders.GetByIdAsync(cmd.OrderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        // Authorization — only the customer or merchant who owns it can cancel
        if (order.CustomerId != cmd.RequestedBy && order.MerchantId != cmd.RequestedBy)
            return Result.Failure("You are not authorized to cancel this order.");

        var result = order.Cancel(cmd.Reason);
        if (!result.IsSuccess)
            return result;

        await _uow.Orders.UpdateAsync(order, ct);
        await _uow.CommitAsync(ct);

        _logger.LogInformation("Order {OrderId} cancelled. Reason: {Reason}", cmd.OrderId, cmd.Reason);
        return Result.Success();
    }
}