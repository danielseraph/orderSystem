// OrderSystem.API/Controllers/WebhooksController.cs
namespace OrderSystem.API.Controllers;

using Application.Payments.Commands.HandleWebhook;
using Domain.Interfaces;
using Infrastructure.Payments;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Models;
using System.Text.Json;

[ApiController]
[Route("api/v1/webhooks")]
public class WebhooksController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IPaymentProvider _paymentProvider;
    private readonly ILogger<WebhooksController> _logger;

    public WebhooksController(
        ISender sender,
        IPaymentProvider paymentProvider,
        ILogger<WebhooksController> logger)
        => (_sender, _paymentProvider, _logger) = (sender, paymentProvider, logger);

    /// <summary>
    /// Receives webhook events from Paystack.
    /// Verifies HMAC signature before processing.
    /// Always returns 200 quickly — processing is async.
    /// </summary>
    [HttpPost("paystack")]
    public async Task<IActionResult> PaystackWebhook(CancellationToken ct)
    {
        // Read raw body before model binding touches it
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync(ct);

        // Verify signature
        var signature = Request.Headers["x-paystack-signature"].ToString();
        if (!_paymentProvider.VerifyWebhookSignature(rawBody, signature))
        {
            _logger.LogWarning(
                "Invalid webhook signature received from {IP}",
                HttpContext.Connection.RemoteIpAddress);
            return Unauthorized(ApiResponse.Fail("Invalid signature."));
        }

        // Deserialize
        PaystackWebhookPayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize<PaystackWebhookPayload>(rawBody);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize Paystack webhook payload.");
            return BadRequest(ApiResponse.Fail("Invalid payload."));
        }

        if (payload?.Data is null)
            return BadRequest(ApiResponse.Fail("Empty payload."));

        _logger.LogInformation(
            "Paystack webhook received. Event: {Event}, Reference: {Reference}",
            payload.Event, payload.Data.Reference);

        var command = new HandlePaymentWebhookCommand(
            Event: payload.Event,
            Reference: payload.Data.Reference,
            Amount: payload.Data.Amount / 100m,
            FailureReason: payload.Data.GatewayResponse
        );

        await _sender.Send(command, ct);

        // Always return 200 to Paystack immediately
        // If we return anything else, Paystack will keep retrying
        return Ok();
    }
}