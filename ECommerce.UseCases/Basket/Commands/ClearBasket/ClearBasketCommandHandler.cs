using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Basket.Dtos;
using MediatR;

namespace ECommerce.UseCases.Basket.Commands.ClearBasket;

public sealed class ClearBasketCommandHandler(IBasketStore basketStore)
    : IRequestHandler<ClearBasketCommand, Result<GetBasketResponse>>
{
    public async Task<Result<GetBasketResponse>> Handle(
        ClearBasketCommand request,
        CancellationToken cancellationToken)
    {
        await basketStore.DeleteAsync(request.BuyerId, cancellationToken);

        var emptyBasket = new GetBasketResponse(request.BuyerId, [], 0, 0m);
        return Result<GetBasketResponse>.Success(emptyBasket);
    }
}