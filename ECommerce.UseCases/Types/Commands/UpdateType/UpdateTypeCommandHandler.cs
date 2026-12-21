using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Types.Specifications;
using MediatR;

namespace ECommerce.UseCases.Types.Commands.UpdateType
{
    public sealed class UpdateTypeCommandHandler(
        IRepository<ProductType> repository
        ,IUnitOfWork unitOfWork) :
        IRequestHandler<UpdateTypeCommand, Result>
    {
        public async Task<Result> Handle(UpdateTypeCommand request, CancellationToken cancellationToken)
        {
            var type = await repository.FirstOrDefaultAsync(new TypeForUpdateSpecification(request.Id), cancellationToken);


            if (type is null)
                return Result.Failure(ProductTypeErrors.NotFound);
            
            var detailsResult = type.UpdateName(request.Name);

            if (detailsResult.IsFailure)
                return detailsResult;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    
    }
}
