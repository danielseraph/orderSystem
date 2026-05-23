namespace OrderSystem.Domain.Entities;

using Common;
using Enums;

public class WebhookOutboxEntry : BaseEntity
{
    public Guid MerchantId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public string TargetUrl { get; private set; } = string.Empty;
    public WebhookStatus Status { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTime? NextRetryAt { get; private set; }
    public string? LastError { get; private set; }

    private WebhookOutboxEntry() { }   // EF constructor

    public static WebhookOutboxEntry Create(
        Guid merchantId, string eventType, string payload, string targetUrl)
    {
        return new WebhookOutboxEntry
        {
            Id = Guid.NewGuid(),
            MerchantId = merchantId,
            EventType = eventType,
            Payload = payload,
            TargetUrl = targetUrl,
            Status = WebhookStatus.Pending,
            AttemptCount = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            NextRetryAt = DateTime.UtcNow
        };
    }

    public void RecordAttempt(bool success, string? error = null)
    {
        AttemptCount++;
        UpdatedAt = DateTime.UtcNow;

        if (success)
        {
            Status = WebhookStatus.Delivered;
            LastError = null;
        }
        else
        {
            LastError = error;
            // Exponential backoff: 30s, 2m, 8m, 30m, 2h
            var delay = TimeSpan.FromSeconds(30 * Math.Pow(4, AttemptCount - 1));
            NextRetryAt = DateTime.UtcNow.Add(delay);

            Status = AttemptCount >= 5
                ? WebhookStatus.DeadLetter
                : WebhookStatus.Failed;
        }
    }
}