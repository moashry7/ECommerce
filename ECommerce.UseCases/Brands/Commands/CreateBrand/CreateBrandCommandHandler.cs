using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.UseCases.Brands.Commands.CreateBrand
{
    public sealed class CreateBrandCommandHandler(
        IRepository<ProductBrand> repository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateBrandCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(CreateBrandCommand command, CancellationToken ct)
        {
            var brandResult = ProductBrand.Create(
                command.Id,
             command.Name);


            if (brandResult.IsFailure)
                return Result<Guid>.Failure(brandResult.Error!);

            var brand = brandResult.Value;
            
            repository.Add(brand);
            
            await unitOfWork.SaveChangesAsync(ct);
            
            return Result<Guid>.Success(brand.Id);
        }

    }
}
