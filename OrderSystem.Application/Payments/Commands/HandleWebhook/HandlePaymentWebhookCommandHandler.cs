// OrderSystem.Application/Payments/Commands/HandleWebhook/HandlePaymentWebhookCommandHandler.cs
namespace OrderSystem.Application.Payments.Commands.HandleWebhook;

using Domain.Common;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Text.Json;

public class HandlePaymentWebhookCommandHandler
    : IRequestHandler<HandlePaymentWebhookCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<HandlePaymentWebhookCommandHandler> _logger;

    public HandlePaymentWebhookCommandHandler(
        IUnitOfWork uow,
        ILogger<HandlePaymentWebhookCommandHandler> logger)
        => (_uow, _logger) = (uow, logger);

    public async Task<Result> Handle(HandlePaymentWebhookCommand cmd, CancellationToken ct)
    {
        var transaction = await _uow.Transactions.GetByReferenceAsync(cmd.Reference, ct);
        if (transaction is null)
        {
            _logger.LogWarning("Webhook received for unknown reference {Reference}", cmd.Reference);
            return Result.Failure("Transaction not found.");
        }

        var order = await _uow.Orders.GetByIdAsync(transaction.OrderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        var merchant = await _uow.Merchants.GetByIdAsync(order.MerchantId, ct);

        switch (cmd.Event)
        {
            case "charge.success":
                transaction.MarkSuccess();
                order.Confirm();

                // Queue outbound webhook to merchant if they have a webhook URL
                if (merchant is not null && !string.IsNullOrEmpty(merchant.WebhookUrl))
                {
                    var payload = JsonSerializer.Serialize(new
                    {
                        @event = "payment.success",
                        orderId = order.Id,
                        transactionId = transaction.Id,
                        reference = transaction.ProviderReference,
                        amount = transaction.Amount.Amount,
                        currency = transaction.Amount.Currency,
                        timestamp = DateTime.UtcNow
                    });

                    var outboxEntry = WebhookOutboxEntry.Create(
                        merchant.Id,
                        "payment.success",
                        payload,
                        merchant.WebhookUrl);

                    await _uow.WebhookOutbox.AddAsync(outboxEntry, ct);
                }
                break;

            case "charge.failed":
                transaction.MarkFailed(cmd.FailureReason ?? "Unknown failure.");
                break;

            default:
                _logger.LogWarning("Unhandled webhook event type: {Event}", cmd.Event);
                return Result.Success(); // Return 200 — we just ignore unknown events
        }

        await _uow.Transactions.UpdateAsync(transaction, ct);
        await _uow.Orders.UpdateAsync(order, ct);
        await _uow.CommitAsync(ct);

        _logger.LogInformation(
            "Webhook {Event} processed for reference {Reference}", cmd.Event, cmd.Reference);

        return Result.Success();
    }
}