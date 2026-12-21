using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Products.Specifications;
using ECommerce.UseCases.Specifications;
using MediatR;

namespace ECommerce.UseCases.Products.Queries.GetProductById
{
    public sealed class GetProductByIdQueryHandler(
     IReadRepository<Product> repository)
     : IRequestHandler<GetProductByIdQuery, Result<GetProductByIdResponse>>
    {
        public async Task<Result<GetProductByIdResponse>> Handle(
            GetProductByIdQuery query, CancellationToken ct)
        {
            var product = await repository.FirstOrDefaultAsync(
                new ProductByIdSpecification(query.Id), ct);

            if (product is null)
                return Result<GetProductByIdResponse>.Failure(ProductErrors.NotFound);

            return Result<GetProductByIdResponse>.Success(product);
        }
    }
}
