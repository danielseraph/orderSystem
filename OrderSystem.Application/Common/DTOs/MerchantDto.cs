// OrderSystem.Application/Common/DTOs/MerchantDto.cs
namespace OrderSystem.Application.Common.DTOs;

public record MerchantDto(
    Guid Id,
    string Name,
    string Email,
    string WebhookUrl,
    bool IsActive,
    DateTime CreatedAt
);