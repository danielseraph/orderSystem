// OrderSystem.API/Controllers/PaymentsController.cs
namespace OrderSystem.API.Controllers;

using Application.Payments.Commands.InitiatePayment;
using Application.Payments.Queries.GetTransaction;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Models;
using Models.Requests;

[ApiController]
[Route("api/v1/payments")]
public class PaymentsController : ControllerBase
{
    private readonly ISender _sender;

    public PaymentsController(ISender sender) => _sender = sender;

    /// <summary>
    /// Initiates a payment for a confirmed order.
    /// Returns a Paystack authorization URL to redirect the user to.
    /// </summary>
    [HttpPost("initiate")]
    public async Task<IActionResult> InitiatePayment(
        [FromBody] InitiatePaymentRequest req,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return BadRequest(ApiResponse.Fail("Idempotency-Key header is required."));

        var command = new InitiatePaymentCommand(
            OrderId: req.OrderId,
            CustomerEmail: req.CustomerEmail,
            CallbackUrl: req.CallbackUrl,
            IdempotencyKey: idempotencyKey
        );

        var result = await _sender.Send(command, ct);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Success(new
            {
                result.Value!.AuthorizationUrl,
                result.Value.Reference,
                result.Value.TransactionId
            }, "Payment initiated. Redirect user to AuthorizationUrl."))
            : BadRequest(ApiResponse.Fail(result.Error));
    }

    /// <summary>
    /// Gets a transaction by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTransaction(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetTransactionQuery(id), ct);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Success(result.Value!))
            : NotFound(ApiResponse.Fail(result.Error));
    }
}