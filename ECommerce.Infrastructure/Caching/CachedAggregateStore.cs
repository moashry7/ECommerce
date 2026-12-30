using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Caching
{
    
    public sealed class HybridCacheAggregateStore<T>(
        HybridCache cache
        , IOptionsMonitor<CacheEntryPolicy> options) :
        ICachedAggregateStore<T> where T : class
    {

        private readonly CacheEntryPolicy _options = options.Get(typeof(T).Name);

        public async Task<T?> GetAsync(string key, CancellationToken ct = default)
        {
            CacheEnvelope<T>? envelope = await cache.TryGetAsync<CacheEnvelope<T>>(key, ct);

            return envelope?.Payload;
        }

        public async Task<T> GetOrCreateAsync(string key, Func<CancellationToken, Task<T>> factory, CancellationToken ct = default)
        {
            var envelope = await cache.GetOrCreateAsync(
                                 key,
                                 async cancel =>
                                 {
                                     var value = await factory(cancel);
                                     var utcNow = DateTime.UtcNow;

                                     return new CacheEnvelope<T> { Payload = value, CreateAtUtc = utcNow, LastAccessUtc = utcNow };
                                 },
                                 CreateEntryOptionsForNewEnvelope(),
                                 cancellationToken: ct
                                 );

            await RefreshExpirationIfNeededAsync(key, envelope, ct);
            return envelope.Payload;
        }


        public async Task RemoveAsync(string key, CancellationToken ct = default)
                           => await cache.RemoveAsync(key, ct);

        public async Task SetAsync(string key, T value, CancellationToken ct = default)
        {
            var existing = await cache.TryGetAsync<CacheEnvelope<T>>(key, ct);

            var envelope = new CacheEnvelope<T>
            {
                Payload = value,
                CreateAtUtc = existing?.CreateAtUtc ?? DateTime.UtcNow,
                LastAccessUtc = DateTime.UtcNow
            };
            await SetOrRemoveIfExpiredAsync(key, envelope, ct);

        }


        #region Helper
                           
        private async Task RefreshExpirationIfNeededAsync(string key, CacheEnvelope<T> envelope, CancellationToken ct)
        {
            var utc = DateTime.UtcNow;
            var age = utc - envelope.LastAccessUtc;

            if (age < TimeSpan.FromMinutes(_options.SlidingRefreshThresholdMinutes))
                return;

            var refreshed = new CacheEnvelope<T>
            {
                Payload = envelope.Payload,
                CreateAtUtc = envelope.CreateAtUtc,
                LastAccessUtc = utc
            };

            await SetOrRemoveIfExpiredAsync(key, refreshed, ct);
        }

        private async Task SetOrRemoveIfExpiredAsync(string key, CacheEnvelope<T> refreshed, CancellationToken ct)
        {
            var expiration = CalculateExpiration(
                refreshed.CreateAtUtc,
                refreshed.LastAccessUtc,
                DateTime.UtcNow);

            if (expiration is null)
            {
                await cache.RemoveAsync(key, ct);
                return;
            }

            await cache.SetAsync(key, refreshed, CreateEntryOptions(expiration.Value), cancellationToken: ct);
        }

        private HybridCacheEntryOptions CreateEntryOptionsForNewEnvelope()
        {
            var utcNow = DateTime.UtcNow;

            var expiration = CalculateExpiration(utcNow, utcNow, utcNow) ?? throw new Exception();

            return CreateEntryOptions(expiration);
        }

        private HybridCacheEntryOptions CreateEntryOptions(TimeSpan expiration)
        {
            var localExpiration = TimeSpan.FromMinutes(_options.LocalCacheExpirationMinutes);

            if (localExpiration > expiration)
                localExpiration = expiration;

            return new HybridCacheEntryOptions
            {
                Expiration = expiration,

                LocalCacheExpiration = localExpiration,


            };
        }

        private TimeSpan? CalculateExpiration(
                          DateTime createAtUtc,
                          DateTime lastAccessedUtc,
                          DateTime utcNow)
        {
            var absoluteRemaining = createAtUtc
                .AddDays(_options.AbsoluteExpirationDays)
                .Subtract(utcNow);

            var slidingRemaning = lastAccessedUtc
                .AddDays(_options.SlidingExpirationDays)
                .Subtract(utcNow);

            if (absoluteRemaining <= TimeSpan.Zero || slidingRemaning <= TimeSpan.Zero)
                return null;


            return absoluteRemaining <= slidingRemaning ? absoluteRemaining : slidingRemaning;
        }


        #endregion


    }
}
