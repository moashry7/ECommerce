//using Asp.Versioning;
//using ECommerce.API.Models;
//using ECommerce.UseCases.Products;
//using ECommerce.UseCases.Products.Dtos;
//using ECommerce.UseCases.Products.Queries.GetAllProducts;
//using ECommerce.UseCases.Products.Queries.GetProductById;
//using Microsoft.AspNetCore.Mvc;

//namespace ECommerce.API.Controllers
//{
//    public class ProductsController(GetAllProductsQuery getAllProductQuery, GetByIdProductQuery getByIdProductQuery) : ApiControllerBase
//    {
//        [HttpGet]
//        [ProducesResponseType(typeof(ApiRespone<IReadOnlyList<GetAllProductsResponse>>), StatusCodes.Status200OK)]
//        public async Task<ActionResult<ApiRespone<IReadOnlyList<GetAllProductsResponse>>>> GetAll(CancellationToken ct = default)
//        {
//            var result = await getAllProductQuery.ExecuteAsync(ct);
//           if(result.IsFailure)
//                return Problem(result);
//           return Ok(ApiRespone<IReadOnlyList<GetAllProductsResponse>>.Ok(result.Value,HttpContext.TraceIdentifier));
//        }



//        /// <summary>
//        /// Retrieves a product by its unique identifier.
//        /// </summary>
//        /// <param name="id">The unique identifier of the product.</param>
//        /// <param name="ct">The cancellation token.</param>
//        /// <returns>
//        /// Returns the product details if found.
//        /// </returns>
//        /// <response code="200">product was found successfully.</response>
//        /// <response code="400">product was not found.</response>

//        [HttpGet("{id:guid}")]
//        [ProducesResponseType(typeof(ApiRespone<GetProductByIdResponse>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<ActionResult<ApiRespone<GetProductByIdResponse>>> GetById(Guid id, CancellationToken ct = default)
//        {
//            var result = await getByIdProductQuery.ExecuteAsync(id, ct);
//            if(result.IsFailure)
//                return Problem(result);
//            return Ok(ApiRespone<GetProductByIdResponse>.Ok(result.Value, HttpContext.TraceIdentifier));
//        }
//    }
//}

using ECommerce.API.Extensions;
using ECommerce.API.Models;
using ECommerce.UseCases.Products.Commands.CreateProduct;
using ECommerce.UseCases.Products.Commands.DeleteProduct;
using ECommerce.UseCases.Products.Commands.UpdateProduct;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Products.Queries;
using ECommerce.UseCases.Products.Queries.GetAllProducts;
using ECommerce.UseCases.Products.Queries.GetPagedProducts;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.API.Controllers
{
    public class ProductsController(ISender sender) : ApiControllerBase
    {
        [HttpGet("paged")]
        [ProducesResponseType(typeof(ApiRespone<IReadOnlyList<GetAllProductsResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiRespone<IReadOnlyList<GetAllProductsResponse>>>> Paged([FromQuery]GetPagedProductsQuery query, CancellationToken ct = default)
        {
            var result = await sender.Send(query, ct);

            if (result.IsFailure)
                return Problem(result);

            return FromPagedResult(result, query.PageNumber, query.PageSize, "Paged products retrieved successfully.");
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiRespone<GetProductByIdResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiRespone<GetProductByIdResponse>>> GetById(Guid id, CancellationToken ct = default)
        {
            var result = await sender.Send(new GetProductByIdQuery(id), ct);

            if (result.IsFailure)
                return Problem(result);

            return Ok(ApiRespone<GetProductByIdResponse>.Ok(result.Value, HttpContext.TraceIdentifier));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiRespone<Guid>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiRespone<Guid>>> Create(CreateProductCommand command, CancellationToken ct = default)
        {
            var result = await sender.Send(command, ct);

            if (result.IsFailure)
                return Problem(result);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Value },
                ApiRespone<Guid>.Ok(result.Value, HttpContext.TraceIdentifier));
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, UpdateProductCommand command, CancellationToken ct = default)
        {
            var result = await sender.Send(command with { Id = id }, ct);

            if (result.IsFailure)
                return Problem(result);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
        {
            var result = await sender.Send(new DeleteProductCommand(id), ct);

            if (result.IsFailure)
                return Problem(result);

            return NoContent();
        }
    }
}
