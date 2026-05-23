// OrderSystem.Domain/Interfaces/IPaymentProvider.cs
namespace OrderSystem.Domain.Interfaces;

public interface IPaymentProvider
{
    Task<InitiatePaymentResult> InitiateAsync(
        InitiatePaymentRequest request, CancellationToken ct = default);

    Task<VerifyPaymentResult> VerifyAsync(
        string reference, CancellationToken ct = default);

    Task<RefundResult> RefundAsync(
        string transactionReference, decimal amount, CancellationToken ct = default);

    /// <summary>
    /// Verifies the HMAC signature on an incoming webhook payload.
    /// Must be called before processing any webhook event.
    /// </summary>
    bool VerifyWebhookSignature(string payload, string signature);
}

// --- Result and Request models (provider-agnostic) ---

public record InitiatePaymentRequest(
    string Reference,
    decimal Amount,
    string Currency,
    string CustomerEmail,
    string CallbackUrl,
    Dictionary<string, string>? Metadata = null
);

public record InitiatePaymentResult(
    bool Success,
    string? AuthorizationUrl,
    string? Reference,
    string? Message
)
{
    public static InitiatePaymentResult Ok(string authUrl, string reference) =>
        new(true, authUrl, reference, null);

    public static InitiatePaymentResult Fail(string message) =>
        new(false, null, null, message);
}

public record VerifyPaymentResult(
    bool Success,
    string? Reference,
    decimal? Amount,
    string? Currency,
    string? Message
)
{
    public static VerifyPaymentResult Ok(string reference, decimal amount, string currency) =>
        new(true, reference, amount, currency, null);

    public static VerifyPaymentResult Fail(string message) =>
        new(false, null, null, null, message);
}

public record RefundResult(
    bool Success,
    string? Message
)
{
    public static RefundResult Ok() => new(true, null);
    public static RefundResult Fail(string message) => new(false, message);
}