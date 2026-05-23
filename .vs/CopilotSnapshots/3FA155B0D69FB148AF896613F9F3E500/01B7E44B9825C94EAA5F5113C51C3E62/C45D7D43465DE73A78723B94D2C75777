// OrderSystem.Application/Common/DTOs/TransactionDto.cs
namespace OrderSystem.Application.Common.DTOs;

using OrderSystem.Domain.Enums;

public record TransactionDto(
    Guid Id,
    Guid OrderId,
    string ProviderReference,
    TransactionStatus Status,
    decimal Amount,
    string Currency,
    string? FailureReason,
    bool IsReconciled,
    DateTime CreatedAt,
    DateTime UpdatedAt
);