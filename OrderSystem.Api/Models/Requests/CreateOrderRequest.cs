// OrderSystem.API/Models/Requests/CreateOrderRequest.cs
namespace OrderSystem.API.Models.Requests;

public record CreateOrderRequest(
    Guid MerchantId,
    List<CreateOrderItemRequest> Items
);

public record CreateOrderItemRequest(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string Currency
);