using ECommerce.API.Extensions;
using ECommerce.API.Models;
using ECommerce.Domain.Constants;
using ECommerce.UseCases.Products.Commands.CreateProduct;
using ECommerce.UseCases.Products.Commands.DeleteProduct;
using ECommerce.UseCases.Products.Commands.UpdateProduct;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Products.Queries;
using ECommerce.UseCases.Products.Queries.GetPagedProducts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.API.Controllers
{
    public class ProductsController(ISender sender, IOutputCacheStore cache) : ApiControllerBase
    {
        private const string AdminRoles = $"{Roles.SuperAdmin},{Roles.Admin}";
        private const string CacheTag = "products";

        [OutputCache(PolicyName = "Products")]
        [HttpGet("paged")]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<GetAllProductsResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IReadOnlyList<GetAllProductsResponse>>>> Paged(
            [FromQuery] GetPagedProductsQuery query, CancellationToken ct = default)
        {
            var result = await sender.Send(query, ct);

            if (result.IsFailure)
                return Problem(result);

            return FromPagedResult(result, query.PageNumber, query.PageSize, "Paged products retrieved successfully.");
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<GetProductByIdResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<GetProductByIdResponse>>> GetById(
            Guid id, CancellationToken ct = default)
        {
            var result = await sender.Send(new GetProductByIdQuery(id), ct);

            if (result.IsFailure)
                return Problem(result);

            return Ok(ApiResponse<GetProductByIdResponse>.Ok(result.Value, HttpContext.TraceIdentifier));
        }

        [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
        [Authorize(Roles = AdminRoles)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<Guid>>> Create(
            [FromForm] CreateProductCommand command, CancellationToken ct = default)
        {
            var result = await sender.Send(command, ct);

            if (result.IsFailure)
                return Problem(result);

            await cache.EvictByTagAsync(CacheTag, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value },
                ApiResponse<Guid>.Ok(result.Value, HttpContext.TraceIdentifier));
        }

        [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
        [Authorize(Roles = AdminRoles)]
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id, UpdateProductCommand command, CancellationToken ct = default)
        {
            var result = await sender.Send(command with { Id = id }, ct);

            if (result.IsFailure)
                return Problem(result);

            await cache.EvictByTagAsync(CacheTag, ct);

            return NoContent();
        }

        [EnableRateLimiting(RateLimitingExtensions.WritesPolicy)]
        [Authorize(Roles = AdminRoles)]
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
        {
            var result = await sender.Send(new DeleteProductCommand(id), ct);

            if (result.IsFailure)
                return Problem(result);

            await cache.EvictByTagAsync(CacheTag, ct);

            return NoContent();
        }
    }
}