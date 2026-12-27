using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Brands.Specifications;
using ECommerce.UseCases.Products.Specifications;
using ECommerce.UseCases.Types.Specifications;
using MediatR;


namespace ECommerce.UseCases.Products.Commands.UpdateProduct
{
    public sealed class UpdateProductCommandHandler(
     IRepository<Product> repository,
     IRepository<ProductBrand> brands,
     IRepository<ProductType> types,
     IUnitOfWork unitOfWork) : IRequestHandler<UpdateProductCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductCommand command, CancellationToken ct)
        {
          
            var product = await repository.FirstOrDefaultAsync(new ProductForUpdateSpecification(command.Id), ct);

            if (product is null)
                return Result.Failure(ProductErrors.NotFound);

            if (!await brands.AnyAsync(new BrandForUpdateSpecification(command.ProductBrandId), ct))
                return Result.Failure(ProductBrandErrors.NotFound);

            if (!await types.AnyAsync(new TypeForUpdateSpecification(command.ProductTypeId), ct))
                return Result.Failure(ProductTypeErrors.NotFound);

            var detailsResult = product.UpdateDetails(
                command.Name,
                command.Description,
                command.PictureUrl,
                command.Price);

            if (detailsResult.IsFailure)
                return detailsResult;

            var brandResult = product.ChangeBrand(command.ProductBrandId);

            if (brandResult.IsFailure)
                return brandResult;

            var typeResult = product.ChangeType(command.ProductTypeId);

            if (typeResult.IsFailure)
                return typeResult;

            await unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    } 
}
