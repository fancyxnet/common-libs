using StackExchange.Redis;
using StackExchange.Redis.KeyspaceIsolation;
using System.Diagnostics.CodeAnalysis;

namespace Cracker.Caching;

public class RedisHelper
{
    private readonly static Lazy<RedisHelper> _lazy = new(() => new RedisHelper());
    public static RedisHelper Instance => _lazy.Value;

    private RedisHelper() { }

    [NotNull]
    public IConnectionMultiplexer? Connection { get; private set; }

    public void Initialize(IConnectionMultiplexer connectionMultiplexer)
    {
        if (connectionMultiplexer != null)
        {
            Connection = connectionMultiplexer;
        }
    }

    public IDatabase CreateDatabase(int db = -1, string? prefix = null)
    {
        if (Connection == null)
        {
            throw new InvalidOperationException("Please call the Initialize method to initialize the connection first");
        }

        IDatabase redis;

        if (db >= 0) redis = Connection.GetDatabase(db);
        else redis = Connection.GetDatabase();

        return !string.IsNullOrEmpty(prefix) ? redis.WithKeyPrefix(prefix) : redis;
    }
}
