using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Types.Specifications;
using MediatR;

namespace ECommerce.UseCases.Types.Commands.DeleteType
{
    public sealed class DeleteTypeCommandHandler(
        IRepository<ProductType> repository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteTypeCommand, Result>
    {
        public async Task<Result> Handle(DeleteTypeCommand request, CancellationToken cancellationToken)
        {
            var type = await repository.FirstOrDefaultAsync(new TypeForDeleteSpecification(request.Id), cancellationToken);

            if (type is null)
                return Result.Failure(ProductTypeErrors.NotFound);

            repository.Delete(type);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
