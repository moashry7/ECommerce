using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Products.Specifications;
using MediatR;

namespace ECommerce.UseCases.Products.Commands.DeleteProduct
{
    public sealed class DeleteProductCommandHandler(
     IRepository<Product> repository,
     IUnitOfWork unitOfWork) : IRequestHandler<DeleteProductCommand, Result>
    {
        public async Task<Result> Handle(DeleteProductCommand command, CancellationToken ct)
        {
            var product = await repository.FirstOrDefaultAsync(
                new ProductForDeleteSpecification(command.Id), ct);

            if (product is null)
                return Result.Failure(ProductErrors.NotFound);

            repository.Delete(product);
            await unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
