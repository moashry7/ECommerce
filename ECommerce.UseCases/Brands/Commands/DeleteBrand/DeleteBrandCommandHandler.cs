using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Brands.Specifications;
using ECommerce.UseCases.Products.Specifications;
using MediatR;

namespace ECommerce.UseCases.Brands.Commands.DeleteBrand
{
    public sealed class DeleteBrandCommandHandler(
     IRepository<ProductBrand> repository,
     IRepository<Product> products,
     IUnitOfWork unitOfWork) : IRequestHandler<DeleteBrandCommand, Result>
    {
        public async Task<Result> Handle(DeleteBrandCommand command, CancellationToken ct)
        {
            var brand = await repository.FirstOrDefaultAsync(
                new BrandForDeleteSpecification(command.Id), ct);

            if (brand is null)
                return Result.Failure(ProductBrandErrors.NotFound);

            if (await products.AnyAsync(new ProductsByBrandSpecification(command.Id), ct))
                return Result.Failure(ProductBrandErrors.HasProducts);

            repository.Delete(brand);

            await unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    
    }
}
