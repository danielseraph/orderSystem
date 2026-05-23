namespace OrderSystem.Domain.Events;

using Common;

public record OrderCreatedEvent(Guid OrderId, Guid CustomerId, Guid MerchantId) : DomainEvent;
public record OrderConfirmedEvent(Guid OrderId) : DomainEvent;
public record OrderCancelledEvent(Guid OrderId, string Reason) : DomainEvent;
public record OrderFulfilledEvent(Guid OrderId) : DomainEvent;