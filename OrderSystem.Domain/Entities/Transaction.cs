namespace OrderSystem.Domain.Entities;

using Common;
using Enums;
using Events;
using ValueObjects;

public class Transaction : BaseEntity
{
    public Guid OrderId { get; private set; }
    public string ProviderReference { get; private set; } = string.Empty;
    public string IdempotencyKey { get; private set; } = string.Empty;
    public TransactionStatus Status { get; private set; }
    public Money Amount { get; private set; } = null!;
    public string? FailureReason { get; private set; }
    public bool IsReconciled { get; private set; }
    public DateTime? ReconciledAt { get; private set; }

    private Transaction() { }   // EF constructor

    public static Transaction Create(Guid orderId, string reference, Money amount, string idempotencyKey)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            ProviderReference = reference,
            IdempotencyKey = idempotencyKey,
            Status = TransactionStatus.Initiated,
            Amount = amount,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        transaction.AddDomainEvent(
            new TransactionInitiatedEvent(transaction.Id, orderId, reference));
        return transaction;
    }

    public Result MarkSuccess()
    {
        if (Status != TransactionStatus.Initiated)
            return Result.Failure($"Cannot mark transaction as success from status '{Status}'.");

        Status = TransactionStatus.Success;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new TransactionSucceededEvent(Id, OrderId, Amount.Amount));
        return Result.Success();
    }

    public Result MarkFailed(string reason)
    {
        if (Status != TransactionStatus.Initiated)
            return Result.Failure($"Cannot mark transaction as failed from status '{Status}'.");

        Status = TransactionStatus.Failed;
        FailureReason = reason;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new TransactionFailedEvent(Id, OrderId, reason));
        return Result.Success();
    }

    public Result MarkRefunded()
    {
        if (Status != TransactionStatus.Success)
            return Result.Failure("Only successful transactions can be refunded.");

        Status = TransactionStatus.Refunded;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new RefundInitiatedEvent(Id, OrderId, Amount.Amount));
        return Result.Success();
    }

    public void MarkReconciled()
    {
        IsReconciled = true;
        ReconciledAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}