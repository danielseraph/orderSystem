// OrderSystem.Application/Payments/Commands/InitiatePayment/InitiatePaymentCommand.cs
namespace OrderSystem.Application.Payments.Commands.InitiatePayment;

using Domain.Common;
using MediatR;

public record InitiatePaymentCommand(
    Guid OrderId,
    string CustomerEmail,
    string CallbackUrl,
    string IdempotencyKey
) : IRequest<Result<InitiatePaymentResponse>>;

public record InitiatePaymentResponse(
    string AuthorizationUrl,
    string Reference,
    Guid TransactionId
);