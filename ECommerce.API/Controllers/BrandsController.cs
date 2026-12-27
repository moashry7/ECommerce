using ECommerce.API.Extensions;
using ECommerce.API.Models;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.Brands.Commands.CreateBrand;
using ECommerce.UseCases.Brands.Commands.DeleteBrand;
using ECommerce.UseCases.Brands.Commands.UpdateBrand;
using ECommerce.UseCases.Brands.Dtos;
using ECommerce.UseCases.Brands.Queries.GetAllBrands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.API.Controllers;

    
public class BrandsController(ISender sender, IOutputCacheStore cache) : ApiControllerBase
{
    private const string AdminRoles = $"{Roles.SuperAdmin},{Roles.Admin}";

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GetAllBrandsResponse>>>> GetAll(CancellationToken ct)
        => FromResult(await sender.Send(new GetAllBrandsQuery(), ct), "Brands retrieved.");

    [Authorize(Roles = AdminRoles)]
    [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<Guid>>> Create(NameRequest request, CancellationToken ct)
        => FromResult(await sender.Send(new CreateBrandCommand(Guid.NewGuid(), request.Name), ct), "Brand created.");

    [Authorize(Roles = AdminRoles)]
    [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, NameRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new UpdateBrandCommand(id, request.Name), ct);
        if (result.IsFailure) return Problem(result);

        await cache.EvictByTagAsync("products", ct);
        return NoContent();
    }

    [Authorize(Roles = AdminRoles)]
    [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new DeleteBrandCommand(id), ct);
        return result.IsFailure ? Problem(result) : NoContent();
    }
}