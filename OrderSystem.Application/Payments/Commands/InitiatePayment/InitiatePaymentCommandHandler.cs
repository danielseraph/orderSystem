// OrderSystem.Application/Payments/Commands/InitiatePayment/InitiatePaymentCommandHandler.cs
namespace OrderSystem.Application.Payments.Commands.InitiatePayment;

using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

public class InitiatePaymentCommandHandler
    : IRequestHandler<InitiatePaymentCommand, Result<InitiatePaymentResponse>>
{
    private readonly IUnitOfWork _uow;
    private readonly IPaymentProvider _paymentProvider;
    private readonly ILogger<InitiatePaymentCommandHandler> _logger;

    public InitiatePaymentCommandHandler(
        IUnitOfWork uow,
        IPaymentProvider paymentProvider,
        ILogger<InitiatePaymentCommandHandler> logger)
        => (_uow, _paymentProvider, _logger) = (uow, paymentProvider, logger);

    public async Task<Result<InitiatePaymentResponse>> Handle(
        InitiatePaymentCommand cmd, CancellationToken ct)
    {
        // Idempotency — return existing transaction if key already used
        var existing = await _uow.Transactions.GetByIdempotencyKeyAsync(cmd.IdempotencyKey, ct);
        if (existing is not null)
            return Result<InitiatePaymentResponse>.Failure(
                "A payment for this order has already been initiated.");

        var order = await _uow.Orders.GetByIdAsync(cmd.OrderId, ct);
        if (order is null)
            return Result<InitiatePaymentResponse>.Failure("Order not found.");

        if (order.Status != OrderStatus.Pending)
            return Result<InitiatePaymentResponse>.Failure(
                $"Order is not in a payable state. Current status: {order.Status}.");

        // Build a unique reference for this payment attempt
        var reference = $"ord_{order.Id:N}_{Guid.NewGuid():N}"[..50];

        var providerRequest = new InitiatePaymentRequest(
            Reference: reference,
            Amount: order.TotalAmount.Amount,
            Currency: order.TotalAmount.Currency,
            CustomerEmail: cmd.CustomerEmail,
            CallbackUrl: cmd.CallbackUrl
        );

        var providerResult = await _paymentProvider.InitiateAsync(providerRequest, ct);
        if (!providerResult.Success)
            return Result<InitiatePaymentResponse>.Failure(
                providerResult.Message ?? "Payment provider error.");

        // Create transaction record
        var transaction = Transaction.Create(
            order.Id,
            providerResult.Reference!,
            order.TotalAmount,
            cmd.IdempotencyKey);

        await _uow.Transactions.AddAsync(transaction, ct);
        await _uow.CommitAsync(ct);

        _logger.LogInformation(
            "Payment initiated for Order {OrderId}. Reference: {Reference}",
            order.Id, reference);

        return Result<InitiatePaymentResponse>.Success(new InitiatePaymentResponse(
            providerResult.AuthorizationUrl!,
            providerResult.Reference!,
            transaction.Id));
    }
}