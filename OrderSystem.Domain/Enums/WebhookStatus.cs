namespace OrderSystem.Domain.Enums;

public enum WebhookStatus
{
    Pending = 0,
    Delivered = 1,
    Failed = 2,
    DeadLetter = 3
}