// OrderSystem.API/Controllers/OrdersController.cs
namespace OrderSystem.API.Controllers;

using Application.Orders.Commands.CancelOrder;
using Application.Orders.Commands.CreateOrder;
using Application.Orders.Commands.FulfilOrder;
using Application.Orders.Queries.GetOrderById;
using Application.Orders.Queries.GetOrdersByMerchant;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using Models.Requests;

[ApiController]
[Route("api/v1/orders")]
public class OrdersController : ControllerBase
{
    private readonly ISender _sender;

    public OrdersController(ISender sender) => _sender = sender;

    /// <summary>
    /// Creates a new order. Requires an Idempotency-Key header.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest req,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return BadRequest(ApiResponse.Fail("Idempotency-Key header is required."));

        var command = new CreateOrderCommand(
            CustomerId: Guid.NewGuid(), // replace with User.GetUserId() after auth
            MerchantId: req.MerchantId,
            Items: req.Items.Select(i => new CreateOrderItemDto(
                i.ProductId, i.ProductName,
                i.Quantity, i.UnitPrice, i.Currency
            )).ToList(),
            IdempotencyKey: idempotencyKey
        );

        var result = await _sender.Send(command, ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetOrder),
                new { id = result.Value!.Id },
                ApiResponse<object>.Success(result.Value, "Order created successfully."))
            : BadRequest(ApiResponse.Fail(result.Error));
    }

    /// <summary>
    /// Gets a single order by ID including all items.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetOrderByIdQuery(id), ct);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Success(result.Value!))
            : NotFound(ApiResponse.Fail(result.Error));
    }

    /// <summary>
    /// Gets all orders for a merchant, with optional status filter.
    /// </summary>
    [HttpGet("merchant/{merchantId:guid}")]
    public async Task<IActionResult> GetOrdersByMerchant(
        Guid merchantId,
        [FromQuery] OrderStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _sender.Send(
            new GetOrdersByMerchantQuery(merchantId, status, page, pageSize), ct);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Success(result.Value!))
            : BadRequest(ApiResponse.Fail(result.Error));
    }

    /// <summary>
    /// Cancels an order. Only the owning customer or merchant can cancel.
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(
        Guid id,
        [FromBody] CancelOrderBody body,
        CancellationToken ct)
    {
        var command = new CancelOrderCommand(
            OrderId: id,
            RequestedBy: body.RequestedBy,
            Reason: body.Reason
        );

        var result = await _sender.Send(command, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Success("Order cancelled successfully."))
            : BadRequest(ApiResponse.Fail(result.Error));
    }

    /// <summary>
    /// Marks an order as fulfilled after successful delivery.
    /// </summary>
    [HttpPost("{id:guid}/fulfil")]
    public async Task<IActionResult> FulfilOrder(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new FulfilOrderCommand(id), ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Success("Order fulfilled successfully."))
            : BadRequest(ApiResponse.Fail(result.Error));
    }
}

public record CancelOrderBody(Guid RequestedBy, string Reason);