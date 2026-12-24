using ECommerce.API.Models;
using ECommerce.UseCases.Orders.Commands.CancelOrder;
using ECommerce.UseCases.Orders.Commands.CreateOrder;
using ECommerce.UseCases.Orders.Commands.CreateOrderPayment;
using ECommerce.UseCases.Orders.Dtos;
using ECommerce.UseCases.Orders.Queries.GetMyOrders;
using ECommerce.UseCases.Orders.Queries.GetOrderById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
public class OrdersController(ISender sender) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Create(CreateOrderCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Order created.");

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<OrderResponse>>>> GetMine(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize is < 1 or > 50 ? 10 : pageSize;

        var result = await sender.Send(new GetMyOrdersQuery(pageNumber, pageSize), ct);
        return FromPagedResult(result, pageNumber, pageSize, "Orders retrieved.");
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> GetById(Guid id, CancellationToken ct)
        => FromResult(await sender.Send(new GetOrderByIdQuery(id), ct), "Order retrieved.");

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Cancel(Guid id, CancellationToken ct)
        => FromResult(await sender.Send(new CancelOrderCommand(id), ct), "Order cancelled.");

    [HttpPost("{id:guid}/pay")]
    public async Task<ActionResult<ApiResponse<PaymentClientSecretResponse>>> Pay(Guid id, CancellationToken ct)
        => FromResult(await sender.Send(new CreateOrderPaymentCommand(id), ct), "Payment intent created.");
}
