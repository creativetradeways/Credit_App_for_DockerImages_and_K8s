using System;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Helpers
{
	public interface IRedisCacheService<T>
	{
		Task<T> GetAsync(string key);
		Task SetAsync(string key, T value, TimeSpan expiration);
		Task<bool> DeleteAsync(string key);
        Task<bool> KeyEixtsAsync(string key);
        Task<bool> DeleteSessionKeysByPrefix(string passedKey);
        Task<T> GetOrCreateAsync(
			string key,
			Func<Task<T>> factory,
			TimeSpan expiration
			);
	}
}
