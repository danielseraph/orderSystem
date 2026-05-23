// OrderSystem.Application/Orders/Commands/FulfilOrder/FulfilOrderCommandHandler.cs
namespace OrderSystem.Application.Orders.Commands.FulfilOrder;

using Domain.Common;
using Domain.Interfaces;
using MediatR;

public class FulfilOrderCommandHandler
    : IRequestHandler<FulfilOrderCommand, Result>
{
    private readonly IUnitOfWork _uow;

    public FulfilOrderCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Result> Handle(FulfilOrderCommand cmd, CancellationToken ct)
    {
        var order = await _uow.Orders.GetByIdAsync(cmd.OrderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        var result = order.Fulfil();
        if (!result.IsSuccess) return result;

        await _uow.Orders.UpdateAsync(order, ct);
        await _uow.CommitAsync(ct);
        return Result.Success();
    }
}