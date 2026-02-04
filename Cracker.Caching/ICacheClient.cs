using StackExchange.Redis;

namespace Cracker.Caching;

public interface ICacheClient : IDatabase
{
    #region custom
    Task SetAsync<T>(string key, T value, TimeSpan? expire = null);

    Task<T?> GetAsync<T>(string key);

    Task<string[]?> KeyPatternAsync(string pattern, int count = 100);

    Task KeyDeleteByPatternAsync(string pattern);

    #endregion
}
