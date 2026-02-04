namespace Cracker.Caching;

public class CacheClientOptions
{
    /// <summary>
    /// Gets or sets the delegate to retrieve the cache prefix.
    /// The prefix is used to isolate cache keys in the same Redis instance.
    /// </summary>
    public Func<IServiceProvider, string>? GetCachingPrefix { get; set; }
}
