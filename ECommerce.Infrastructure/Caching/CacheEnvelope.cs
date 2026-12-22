
namespace ECommerce.Infrastructure.Caching
{
    public sealed class CacheEnvelope<T>
    {
        public required T Payload { get; init; }

        public DateTime CreateAtUtc { get; init; }
        public DateTime LastAccessUtc { get; init; }



    }
}