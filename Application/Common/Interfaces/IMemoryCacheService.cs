using System;
using System.Threading.Tasks;

namespace Application.Common.Interfaces;

public interface IMemoryCacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan absoluteExpiration);
    Task RemoveAsync(string key);
    Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan absoluteExpiration);
}
