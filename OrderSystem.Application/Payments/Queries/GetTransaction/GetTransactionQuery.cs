// OrderSystem.Application/Payments/Queries/GetTransaction/GetTransactionQuery.cs
namespace OrderSystem.Application.Payments.Queries.GetTransaction;

using Common.DTOs;
using Domain.Common;
using MediatR;

public record GetTransactionQuery(Guid TransactionId) : IRequest<Result<TransactionDto>>;