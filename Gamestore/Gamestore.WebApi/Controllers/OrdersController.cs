using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Orders.Dto;
using Gamestore.Application.Features.Payments.Dto;
using Gamestore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public sealed class OrdersController(IOrderService orders, IPaymentService paymentService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = DefaultAccessRights.ViewOrders)]
    [ProducesResponseType(typeof(IReadOnlyList<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetOrders(CancellationToken ct)
    {
        var value = await orders.GetOrdersAsync(ct);
        return Ok(value);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.ViewOrders)]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> GetOrder(Guid id, CancellationToken ct)
    {
        var order = await orders.GetOrderAsync(id, ct);
        return Ok(order);
    }

    [HttpGet("{id:guid}/details")]
    [Authorize(Policy = DefaultAccessRights.ViewOrders)]
    [ProducesResponseType(typeof(IReadOnlyList<OrderItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<OrderItemResponse>>> GetOrderDetails(Guid id, CancellationToken ct)
    {
        var items = await orders.GetOrderDetailsAsync(id, ct);
        return Ok(items);
    }

    [HttpGet("cart")]
    [Authorize(Policy = DefaultAccessRights.ViewGame)]
    [ProducesResponseType(typeof(IReadOnlyList<OrderItemResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderItemResponse>>> GetCart(CancellationToken ct)
    {
        var items = await orders.GetCartAsync(ct);
        return Ok(items);
    }

    [HttpDelete("cart/{key}")]
    [Authorize(Policy = DefaultAccessRights.ViewGame)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFromCart(string key, CancellationToken ct)
    {
        await orders.RemoveGameFromCartAsync(key, ct);
        return NoContent();
    }

    [HttpGet("payment-methods")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PaymentMethodResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaymentMethodResponse>> GetPaymentMethods(CancellationToken ct)
    {
        var response = await paymentService.GetPaymentMethodsAsync(ct);
        return Ok(response);
    }

    [HttpPost("payment")]
    [Authorize(Policy = DefaultAccessRights.ViewGame)]
    [ProducesResponseType(typeof(BankInvoiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(IBoxPaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Pay([FromBody] PaymentRequest request, CancellationToken ct)
    {
        var result = await paymentService.ProcessPaymentAsync(request, ct);

        if (result.Body is null)
        {
            return StatusCode(result.StatusCode);
        }

        return StatusCode(result.StatusCode, result.Body);
    }

    [HttpPost("{id:guid}/details/{key}")]
    [Authorize(Policy = DefaultAccessRights.EditOrders)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddOrderDetail(Guid id, string key, CancellationToken ct)
    {
        await orders.AddOrderDetailAsync(id, key, ct);
        return NoContent();
    }

    [HttpPatch("details/{id:guid}/quantity")]
    [Authorize(Policy = DefaultAccessRights.EditOrders)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateDetailQuantity(Guid id, [FromBody] UpdateOrderDetailQuantityRequest request, CancellationToken ct)
    {
        await orders.UpdateOrderDetailQuantityAsync(id, request.Count, ct);
        return NoContent();
    }

    [HttpDelete("details/{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.EditOrders)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteDetail(Guid id, CancellationToken ct)
    {
        await orders.DeleteOrderDetailAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/ship")]
    [Authorize(Policy = DefaultAccessRights.ShipOrder)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Ship(Guid id, CancellationToken ct)
    {
        await orders.ShipOrderAsync(id, ct);
        return NoContent();
    }
}
