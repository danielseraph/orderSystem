// OrderSystem.API/Models/Requests/InitiatePaymentRequest.cs
namespace OrderSystem.API.Models.Requests;

public record InitiatePaymentRequest(
    Guid OrderId,
    string CustomerEmail,
    string CallbackUrl
);