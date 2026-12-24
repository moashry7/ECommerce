using ECommerce.API.Extensions;
using ECommerce.API.Models;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.Types.Commands.CreateType;
using ECommerce.UseCases.Types.Commands.DeleteType;
using ECommerce.UseCases.Types.Commands.UpdateType;
using ECommerce.UseCases.Types.Dtos;
using ECommerce.UseCases.Types.Queries.GetAllTypes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.API.Controllers;


public class TypesController(ISender sender, IOutputCacheStore cache) : ApiControllerBase
{
    private const string AdminRoles = $"{Roles.SuperAdmin},{Roles.Admin}";

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GetAllTypesResponse>>>> GetAll(CancellationToken ct)
        => FromResult(await sender.Send(new GetAllTypesQuery(), ct), "Types retrieved.");

    [Authorize(Roles = AdminRoles)]
    [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<Guid>>> Create(NameRequest request, CancellationToken ct)
        => FromResult(await sender.Send(new CreateTypeCommand(Guid.NewGuid(), request.Name), ct), "Type created.");

    [Authorize(Roles = AdminRoles)]
    [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, NameRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new UpdateTypeCommand(id, request.Name), ct);
        if (result.IsFailure) return Problem(result);

        await cache.EvictByTagAsync("products", ct);
        return NoContent();
    }

    [Authorize(Roles = AdminRoles)]
    [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new DeleteTypeCommand(id), ct);
        return result.IsFailure ? Problem(result) : NoContent();
    }
}