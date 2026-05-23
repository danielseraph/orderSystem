// OrderSystem.Application/Payments/Queries/GetTransaction/GetTransactionQueryHandler.cs
namespace OrderSystem.Application.Payments.Queries.GetTransaction;

using Common.DTOs;
using Domain.Common;
using Domain.Interfaces;
using MediatR;

public class GetTransactionQueryHandler
    : IRequestHandler<GetTransactionQuery, Result<TransactionDto>>
{
    private readonly IUnitOfWork _uow;

    public GetTransactionQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Result<TransactionDto>> Handle(
        GetTransactionQuery query, CancellationToken ct)
    {
        var transaction = await _uow.Transactions.GetByIdAsync(query.TransactionId, ct);
        if (transaction is null)
            return Result<TransactionDto>.Failure("Transaction not found.");

        return Result<TransactionDto>.Success(new TransactionDto(
            transaction.Id,
            transaction.OrderId,
            transaction.ProviderReference,
            transaction.Status,
            transaction.Amount.Amount,
            transaction.Amount.Currency,
            transaction.FailureReason,
            transaction.IsReconciled,
            transaction.CreatedAt,
            transaction.UpdatedAt
        ));
    }
}