using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Brands.Specifications;
using ECommerce.UseCases.Products.Specifications;
using MediatR;


namespace ECommerce.UseCases.Brands.Commands.UpdateBrand
{
    public sealed class UpdateBrandCommandHandler(
     IRepository<ProductBrand> repository,
     IUnitOfWork unitOfWork) : IRequestHandler<UpdateBrandCommand, Result>
    {
        public async Task<Result> Handle(UpdateBrandCommand command, CancellationToken ct)
        {
            var brand = await repository.FirstOrDefaultAsync(new BrandForUpdateSpecification(command.Id), ct);

            if (brand is null)
                return Result.Failure(ProductBrandErrors.NotFound);

            var detailsResult = brand.UpdateName(command.Name);

            if (detailsResult.IsFailure)
                return detailsResult;

            await unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }

    }
}