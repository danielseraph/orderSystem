// OrderSystem.Infrastructure/Notifications/IEmailService.cs
namespace OrderSystem.Infrastructure.Notifications;

public interface IEmailService
{
    Task SendOrderConfirmationAsync(
        string toEmail, string customerName,
        Guid orderId, decimal amount, string currency,
        CancellationToken ct = default);

    Task SendPaymentSuccessAsync(
        string toEmail, string customerName,
        Guid orderId, string reference,
        decimal amount, string currency,
        CancellationToken ct = default);

    Task SendPaymentFailedAsync(
        string toEmail, string customerName,
        Guid orderId, string reason,
        CancellationToken ct = default);
}