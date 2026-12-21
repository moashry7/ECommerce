using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Products.Specifications;
using MediatR;

namespace ECommerce.UseCases.Brands.Commands.DeleteBrand
{
    public sealed class DeleteBrandCommandHandler(
     IRepository<ProductBrand> repository,
     IUnitOfWork unitOfWork) : IRequestHandler<DeleteBrandCommand, Result>
    {
        public async Task<Result> Handle(DeleteBrandCommand command, CancellationToken ct)
        {
            var brand = await repository.FirstOrDefaultAsync(
                new BrandForDeleteSpecification(command.Id), ct);

            if (brand is null)
                return Result.Failure(ProductBrandErrors.NotFound);

            repository.Delete(brand);

            await unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    
    }
}
