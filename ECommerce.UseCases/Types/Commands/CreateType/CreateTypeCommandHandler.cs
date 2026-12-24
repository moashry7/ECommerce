using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Products.Specifications;
using MediatR;

namespace ECommerce.UseCases.Types.Commands.CreateType
{
    public class CreateTypeCommandHandler(
        IRepository<ProductType> repository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateTypeCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(CreateTypeCommand request, CancellationToken cancellationToken)
        {
            if (await repository.AnyAsync(new TypeByNameSpecification(request.Name), cancellationToken))
                return Result<Guid>.Failure(ProductTypeErrors.AlreadyExists);

            var typeResult = ProductType.Create(request.Id, request.Name);

            if (typeResult.IsFailure)
                return Result<Guid>.Failure(typeResult.Error!);

            var type = typeResult.Value;
            repository.Add(type);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(type.Id);
        }
    }
}