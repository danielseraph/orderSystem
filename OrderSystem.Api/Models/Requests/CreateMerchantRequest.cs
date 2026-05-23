// OrderSystem.API/Models/Requests/CreateMerchantRequest.cs
namespace OrderSystem.API.Models.Requests;

public record CreateMerchantRequest(
    string Name,
    string Email,
    string WebhookUrl
);