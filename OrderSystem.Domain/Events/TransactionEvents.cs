namespace OrderSystem.Domain.Events;

using Common;

public record TransactionInitiatedEvent(Guid TransactionId, Guid OrderId, string Reference) : DomainEvent;
public record TransactionSucceededEvent(Guid TransactionId, Guid OrderId, decimal Amount) : DomainEvent;
public record TransactionFailedEvent(Guid TransactionId, Guid OrderId, string Reason) : DomainEvent;
public record RefundInitiatedEvent(Guid TransactionId, Guid OrderId, decimal Amount) : DomainEvent;