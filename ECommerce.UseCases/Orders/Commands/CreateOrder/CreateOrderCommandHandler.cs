using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.DeliveryMethods.Specifications;
using ECommerce.UseCases.Orders.Dtos;
using ECommerce.UseCases.Orders.Specifications;
using ECommerce.UseCases.Products.Specifications;
using MediatR;

namespace ECommerce.UseCases.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommandHandler(
    ICurrentUserService currentUser,
    IBasketStore basketStore,
    IReadRepository<UserAddress> addressRepository,
    IRepository<DeliveryMethod> deliveryMethodRepository,
    IRepository<Order> orderRepository,
    IUnitOfWork unitOfWork,
    IReadRepository<Product> productRepository)

    : IRequestHandler<CreateOrderCommand, Result<OrderResponse>>
{
    public async Task<Result<OrderResponse>> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            return Result<OrderResponse>.Failure(OrderErrors.Unauthorized);

        var userId = currentUser.UserId.Value;

        var address = await addressRepository.FirstOrDefaultAsync(
            new UserAddressByIdForUserSpecification(request.ShippingAddressId, userId),
            cancellationToken);

        if (address is null)
            return Result<OrderResponse>.Failure(OrderErrors.ShippingAddressNotFound);

        var deliveryMethod = await deliveryMethodRepository.FirstOrDefaultAsync(
            new DeliveryMethodForWriteSpecification(request.DeliveryMethodId),
            cancellationToken);

        if (deliveryMethod is null)
            return Result<OrderResponse>.Failure(DeliveryMethodErrors.NotFound);

        var basket = await basketStore.GetAsync(userId, cancellationToken);
        if (basket is null || basket.Items.Count == 0)
            return Result<OrderResponse>.Failure(OrderErrors.EmptyBasket);

        var ids = basket.Items.Select(i => i.ProductId).ToList();

        var products = await productRepository.ListAsync(
            new ProductsForBasketSpecification(ids), cancellationToken);

        // A product may have been deleted after it was added to the basket.
        if (products.Count != ids.Count)
            return Result<OrderResponse>.Failure(ProductErrors.NotFound);

        var byId = products.ToDictionary(p => p.Id);

        // Price, name and picture come from the database, only the quantity from the basket.
        var lines = basket.Items
            .Select(i =>
            {
                var product = byId[i.ProductId];
                return (product.Id, product.Name, product.PictureUrl, product.Price, i.Quantity);
            })
            .ToList();

        var createResult = Order.Create(
            Guid.NewGuid(),
            userId,
            deliveryMethod,
            address,
            lines);

        if (createResult.IsFailure)
            return Result<OrderResponse>.Failure(createResult.Error);

        var order = createResult.Value;
        orderRepository.Add(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        basket.Clear();
        await basketStore.SaveAsync(basket, cancellationToken);

        return Result<OrderResponse>.Success(OrderMappings.ToResponse(order));
    }
}
