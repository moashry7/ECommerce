using ECommerce.API.Models;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.DeliveryMethods.Commands.CreateDeliveryMethod;
using ECommerce.UseCases.DeliveryMethods.Commands.DeleteDeliveryMethod;
using ECommerce.UseCases.DeliveryMethods.Commands.UpdateDeliveryMethod;
using ECommerce.UseCases.DeliveryMethods.Dtos;
using ECommerce.UseCases.DeliveryMethods.Queries.GetDeliveryMethodById;
using ECommerce.UseCases.DeliveryMethods.Queries.GetDeliveryMethods;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/v{version:apiVersion}/delivery-methods")]
public class DeliveryMethodsController(ISender sender) : ApiControllerBase
{
    private const string AdminRoles = $"{Roles.SuperAdmin},{Roles.Admin}";

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DeliveryMethodResponse>>>> GetAll(
        [FromQuery] bool? availableOnly, CancellationToken ct)
        => FromResult(await sender.Send(new GetDeliveryMethodsQuery(availableOnly ?? true), ct), "Delivery methods retrieved.");

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> GetById(Guid id, CancellationToken ct)
        => FromResult(await sender.Send(new GetDeliveryMethodByIdQuery(id), ct), "Delivery method retrieved.");

    [Authorize(Roles = AdminRoles)]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> Create(
        CreateDeliveryMethodCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Delivery method created.");

    [Authorize(Roles = AdminRoles)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<DeliveryMethodResponse>>> Update(
        Guid id, UpdateDeliveryMethodRequest request, CancellationToken ct)
    {
        var command = new UpdateDeliveryMethodCommand(
            id, request.Name, request.Price, request.EstimatedDeliveryTime,
            request.Description, request.IsAvailable, request.DisplayOrder);

        return FromResult(await sender.Send(command, ct), "Delivery method updated.");
    }

    [Authorize(Roles = AdminRoles)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new DeleteDeliveryMethodCommand(id), ct);
        return result.IsFailure ? Problem(result) : NoContent();
    }
}
