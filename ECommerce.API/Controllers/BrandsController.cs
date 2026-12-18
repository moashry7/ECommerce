using ECommerce.API.Models;
using ECommerce.UseCases.Brands.Dtos;
using ECommerce.UseCases.Brands.Queries.GetAllBrands;
using ECommerce.UseCases.Products.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{

    public class BrandsController(ISender sender) : ApiControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(ApiRespone<IReadOnlyList<GetAllProductsResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiRespone<IReadOnlyList<GetAllProductsResponse>>>> GetAll(CancellationToken ct = default)
        {
            var result = await sender.Send(new GetAllBrandsQuery(), ct);

            if (result.IsFailure)
                return Problem(result);

            return Ok(ApiRespone<IReadOnlyList<GetAllBrandsResponse>>.Ok(result.Value, HttpContext.TraceIdentifier));
        }
    }
}