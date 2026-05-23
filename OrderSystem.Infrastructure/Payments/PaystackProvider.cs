// OrderSystem.Infrastructure/Payments/PaystackProvider.cs
namespace OrderSystem.Infrastructure.Payments;

using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class PaystackProvider : IPaymentProvider
{
    private readonly HttpClient _http;
    private readonly PaystackOptions _options;
    private readonly ILogger<PaystackProvider> _logger;

    public PaystackProvider(
        HttpClient http,
        IOptions<PaystackOptions> options,
        ILogger<PaystackProvider> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<InitiatePaymentResult> InitiateAsync(
        InitiatePaymentRequest request, CancellationToken ct = default)
    {
        try
        {
            var body = new
            {
                reference = request.Reference,
                amount = (long)(request.Amount * 100),  // convert to kobo
                currency = request.Currency,
                email = request.CustomerEmail,
                callback_url = request.CallbackUrl,
                metadata = request.Metadata
            };

            _logger.LogInformation(
                "Initiating payment with Paystack. Reference: {Reference}, Amount: {Amount} {Currency}",
                request.Reference, request.Amount, request.Currency);

            var response = await _http.PostAsJsonAsync(
                "/transaction/initialize", body, ct);

            var raw = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Paystack returned {StatusCode}: {Body}",
                    response.StatusCode, raw);
                return InitiatePaymentResult.Fail(
                    $"Provider returned {response.StatusCode}");
            }

            var result = JsonSerializer.Deserialize<PaystackInitResponse>(raw);

            if (result?.Status != true || result.Data is null)
            {
                _logger.LogError("Paystack initiation failed: {Message}", result?.Message);
                return InitiatePaymentResult.Fail(result?.Message ?? "Unknown provider error.");
            }

            _logger.LogInformation(
                "Paystack payment initiated. Reference: {Reference}",
                result.Data.Reference);

            return InitiatePaymentResult.Ok(
                result.Data.AuthorizationUrl,
                result.Data.Reference);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling Paystack InitiateAsync.");
            return InitiatePaymentResult.Fail("Could not reach payment provider.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in PaystackProvider.InitiateAsync.");
            return InitiatePaymentResult.Fail("An unexpected error occurred.");
        }
    }

    public async Task<VerifyPaymentResult> VerifyAsync(
        string reference, CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Verifying payment with Paystack. Reference: {Reference}", reference);

            var response = await _http.GetAsync(
                $"/transaction/verify/{reference}", ct);

            var raw = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Paystack verify returned {StatusCode}: {Body}",
                    response.StatusCode, raw);
                return VerifyPaymentResult.Fail(
                    $"Provider returned {response.StatusCode}");
            }

            var result = JsonSerializer.Deserialize<PaystackVerifyResponse>(raw);

            if (result?.Data is null)
                return VerifyPaymentResult.Fail("Empty response from provider.");

            if (result.Data.Status != "success")
            {
                _logger.LogWarning(
                    "Payment verification failed for {Reference}: {GatewayResponse}",
                    reference, result.Data.GatewayResponse);
                return VerifyPaymentResult.Fail(result.Data.GatewayResponse);
            }

            // Convert kobo back to naira
            var amount = result.Data.Amount / 100m;

            _logger.LogInformation(
                "Payment verified successfully. Reference: {Reference}, Amount: {Amount}",
                reference, amount);

            return VerifyPaymentResult.Ok(
                result.Data.Reference,
                amount,
                result.Data.Currency);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling Paystack VerifyAsync.");
            return VerifyPaymentResult.Fail("Could not reach payment provider.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in PaystackProvider.VerifyAsync.");
            return VerifyPaymentResult.Fail("An unexpected error occurred.");
        }
    }

    public async Task<RefundResult> RefundAsync(
        string transactionReference, decimal amount, CancellationToken ct = default)
    {
        try
        {
            var body = new
            {
                transaction = transactionReference,
                amount = (long)(amount * 100)  // convert to kobo
            };

            _logger.LogInformation(
                "Initiating refund with Paystack. Reference: {Reference}, Amount: {Amount}",
                transactionReference, amount);

            var response = await _http.PostAsJsonAsync("/refund", body, ct);
            var raw = await response.Content.ReadAsStringAsync(ct);

            var result = JsonSerializer.Deserialize<PaystackRefundResponse>(raw);

            if (result?.Status != true)
            {
                _logger.LogError(
                    "Paystack refund failed for {Reference}: {Message}",
                    transactionReference, result?.Message);
                return RefundResult.Fail(result?.Message ?? "Refund failed.");
            }

            _logger.LogInformation(
                "Refund successful for reference: {Reference}", transactionReference);

            return RefundResult.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in PaystackProvider.RefundAsync.");
            return RefundResult.Fail("An unexpected error occurred.");
        }
    }

    public bool VerifyWebhookSignature(string payload, string signature)
    {
        try
        {
            var keyBytes = Encoding.UTF8.GetBytes(_options.SecretKey);
            var payloadBytes = Encoding.UTF8.GetBytes(payload);

            var hash = HMACSHA512.HashData(keyBytes, payloadBytes);
            var computedSignature = Convert.ToHexString(hash).ToLowerInvariant();

            var isValid = computedSignature.Equals(
                signature.ToLowerInvariant(),
                StringComparison.Ordinal);

            if (!isValid)
                _logger.LogWarning(
                    "Webhook signature mismatch. Expected: {Computed}, Got: {Received}",
                    computedSignature, signature);

            return isValid;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying webhook signature.");
            return false;
        }
    }
}