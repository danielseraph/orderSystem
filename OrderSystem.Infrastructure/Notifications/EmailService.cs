// OrderSystem.Infrastructure/Notifications/EmailService.cs
namespace OrderSystem.Infrastructure.Notifications;

using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class EmailService : IEmailService
{
    private readonly EmailOptions _options;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<EmailOptions> options,
        ILogger<EmailService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendOrderConfirmationAsync(
        string toEmail, string customerName,
        Guid orderId, decimal amount, string currency,
        CancellationToken ct = default)
    {
        var subject = $"Order Confirmed — {orderId}";
        var body = $"""
            <h2>Hi {customerName},</h2>
            <p>Your order has been received and is being processed.</p>
            <p><strong>Order ID:</strong> {orderId}</p>
            <p><strong>Amount:</strong> {currency} {amount:F2}</p>
            <p>We'll notify you once payment is confirmed.</p>
            """;

        await SendAsync(toEmail, subject, body, ct);
    }

    public async Task SendPaymentSuccessAsync(
        string toEmail, string customerName,
        Guid orderId, string reference,
        decimal amount, string currency,
        CancellationToken ct = default)
    {
        var subject = $"Payment Successful — {reference}";
        var body = $"""
            <h2>Hi {customerName},</h2>
            <p>Your payment was successful.</p>
            <p><strong>Order ID:</strong> {orderId}</p>
            <p><strong>Reference:</strong> {reference}</p>
            <p><strong>Amount Paid:</strong> {currency} {amount:F2}</p>
            <p>Thank you for your order!</p>
            """;

        await SendAsync(toEmail, subject, body, ct);
    }

    public async Task SendPaymentFailedAsync(
        string toEmail, string customerName,
        Guid orderId, string reason,
        CancellationToken ct = default)
    {
        var subject = $"Payment Failed — Order {orderId}";
        var body = $"""
            <h2>Hi {customerName},</h2>
            <p>Unfortunately your payment could not be processed.</p>
            <p><strong>Order ID:</strong> {orderId}</p>
            <p><strong>Reason:</strong> {reason}</p>
            <p>Please try again or contact support.</p>
            """;

        await SendAsync(toEmail, subject, body, ct);
    }

    private async Task SendAsync(
        string toEmail, string subject,
        string htmlBody, CancellationToken ct)
    {
        try
        {
            using var client = new SmtpClient(_options.SmtpHost, _options.SmtpPort)
            {
                Credentials = new NetworkCredential(
                    _options.Username, _options.Password),
                EnableSsl = true
            };

            using var message = new MailMessage
            {
                From = new MailAddress(_options.FromAddress, _options.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            message.To.Add(toEmail);

            await client.SendMailAsync(message, ct);

            _logger.LogInformation(
                "Email sent to {Email}. Subject: {Subject}", toEmail, subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to send email to {Email}. Subject: {Subject}", toEmail, subject);
            // We don't throw — email failure should never break the payment flow
        }
    }
}