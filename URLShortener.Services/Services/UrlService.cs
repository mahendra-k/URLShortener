using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using URLShortener.Services.DB;

public class UrlService : IUrlService
{
    private readonly UrlDbContext _db;
    private readonly StackExchange.Redis.IDatabase _redis;

    private const string RedisCounterKey = "url:counter";

    public UrlService(UrlDbContext db, IConnectionMultiplexer redis)
    {
        _db = db;
        _redis = redis.GetDatabase();
    }

    public async Task<string> CreateShortUrlAsync(string originalUrl)
    {
        // 1. Generate unique ID using Redis
        long id = await _redis.StringIncrementAsync(RedisCounterKey);

        // 2. Convert to Base62
        string shortCode = Base62Encoder.Encode(id);

        // 3. Save to SQL
        var entity = new ShortUrl
        {
            Id = id,
            ShortCode = shortCode,
            OriginalUrl = originalUrl
        };

        _db.ShortUrls.Add(entity);
        await _db.SaveChangesAsync();

        // 4. Cache mapping in Redis
        await _redis.StringSetAsync($"url:{shortCode}", originalUrl);

        return shortCode;
    }

    public async Task<string?> GetOriginalUrlAsync(string shortCode)
    {
        // 1. Try Redis cache
        var cachedUrl = await _redis.StringGetAsync($"url:{shortCode}");
        if (cachedUrl.HasValue)
            return cachedUrl!;

        // 2. Fallback to SQL
        var entity = await _db.ShortUrls
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ShortCode == shortCode);

        if (entity == null) return null;

        // 3. Cache result
        await _redis.StringSetAsync($"url:{shortCode}", entity.OriginalUrl);

        return entity.OriginalUrl;
    }
}
