// OrderSystem.Application/Payments/Commands/HandleWebhook/HandlePaymentWebhookCommand.cs
namespace OrderSystem.Application.Payments.Commands.HandleWebhook;

using Domain.Common;
using MediatR;

public record HandlePaymentWebhookCommand(
    string Event,
    string Reference,
    decimal Amount,
    string? FailureReason = null
) : IRequest<Result>;