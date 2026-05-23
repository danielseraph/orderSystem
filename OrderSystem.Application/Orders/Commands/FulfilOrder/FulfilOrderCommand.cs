// OrderSystem.Application/Orders/Commands/FulfilOrder/FulfilOrderCommand.cs
namespace OrderSystem.Application.Orders.Commands.FulfilOrder;

using Domain.Common;
using MediatR;

public record FulfilOrderCommand(Guid OrderId) : IRequest<Result>;