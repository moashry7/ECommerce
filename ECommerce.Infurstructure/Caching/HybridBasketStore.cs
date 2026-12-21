using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using MediatR;

namespace ECommerce.Infrastructure.Caching
{
    public class HybridBasketStore(ICachedAggregateStore<BasketEntity> store) : IBasketStore
    {
        public Task DeleteAsync(Guid buyerId, CancellationToken ct = default)
        => store.RemoveAsync(BuildCacheKey(buyerId), ct);

        public Task<BasketEntity?> GetAsync(Guid buyerId, CancellationToken ct = default)
        => store.GetAsync(BuildCacheKey(buyerId), ct);

        public Task<BasketEntity> GetOrCreateAsync(Guid buyerId, CancellationToken ct = default)
        => store.GetOrCreateAsync(
                BuildCacheKey(buyerId),
                async cancel =>
                {
                    var createResult = BasketEntity.CreateEmpty(buyerId);

                    if (createResult.IsFailure)
                        throw new Exception();

                    return createResult.Value;
                },
                ct
            );

        public Task SaveAsync(BasketEntity basket, CancellationToken ct = default)
        => store.SetAsync(BuildCacheKey(basket.BuyerId), basket, ct);



        private static string BuildCacheKey(Guid buyerId) => $"Basket {buyerId}";
    }
}
