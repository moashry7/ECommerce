using ECommerce.Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace ECommerce.UseCases.Products.Commands.CreateProduct
{
    public sealed record CreateProductCommand(string Name, string Description, IFormFile Image, decimal Price, Guid ProductBrandId, Guid ProductTypeId)
        : IRequest<Result<Guid>>;

}
