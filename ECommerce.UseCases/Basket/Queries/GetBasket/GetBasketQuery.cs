using ECommerce.Domain.Shared;
using ECommerce.UseCases.Basket.Dtos;
using MediatR;

namespace ECommerce.UseCases.Basket.Queries.GetBasket;

public sealed record GetBasketQuery(Guid BuyerId) : IRequest<Result<GetBasketResponse>>;



