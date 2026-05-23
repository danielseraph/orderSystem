namespace OrderSystem.Domain.Entities;

using Common;
using Enums;
using Events;
using ValueObjects;

public class Order : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public Guid MerchantId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money TotalAmount { get; private set; } = null!;
    public string IdempotencyKey { get; private set; } = string.Empty;
    public string? CancellationReason { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    private Order() { }   // EF constructor

    public static Order Create(
        Guid customerId,
        Guid merchantId,
        List<OrderItem> items,
        string idempotencyKey)
    {
        if (!items.Any())
            throw new ArgumentException("Order must have at least one item.", nameof(items));

        var currency = items.First().UnitPrice.Currency;
        var total = items.Sum(i => i.Subtotal.Amount);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            MerchantId = merchantId,
            Status = OrderStatus.Pending,
            IdempotencyKey = idempotencyKey,
            TotalAmount = new Money(total, currency),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        order._items.AddRange(items);
        order.AddDomainEvent(new OrderCreatedEvent(order.Id, customerId, merchantId));
        return order;
    }

    public Result Confirm()
    {
        if (Status != OrderStatus.Pending)
            return Result.Failure($"Cannot confirm an order with status '{Status}'.");

        Status = OrderStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new OrderConfirmedEvent(Id));
        return Result.Success();
    }

    public Result Fulfil()
    {
        if (Status != OrderStatus.Confirmed)
            return Result.Failure($"Cannot fulfil an order with status '{Status}'.");

        Status = OrderStatus.Fulfilled;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new OrderFulfilledEvent(Id));
        return Result.Success();
    }

    public Result Cancel(string reason)
    {
        if (Status is OrderStatus.Fulfilled or OrderStatus.Cancelled)
            return Result.Failure($"Cannot cancel an order with status '{Status}'.");

        Status = OrderStatus.Cancelled;
        CancellationReason = reason;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new OrderCancelledEvent(Id, reason));
        return Result.Success();
    }
}