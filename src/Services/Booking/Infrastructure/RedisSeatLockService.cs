using Booking.Application.Commands;
using StackExchange.Redis;

namespace Booking.Infrastructure;

public class RedisSeatLockService : ISeatLockService
{
    private readonly IDatabase _redis;

    public RedisSeatLockService(IConnectionMultiplexer redis) =>
        _redis = redis.GetDatabase();

    public async Task<bool> TryLockAsync(Guid eventId, string seat, TimeSpan ttl, CancellationToken ct = default)
    {
        var key = $"seat-lock:{eventId}:{seat}";
        return await _redis.StringSetAsync(key, "locked", ttl, When.NotExists);
    }

    public async Task ReleaseAsync(Guid eventId, string seat, CancellationToken ct = default)
    {
        var key = $"seat-lock:{eventId}:{seat}";
        await _redis.KeyDeleteAsync(key);
    }
}
