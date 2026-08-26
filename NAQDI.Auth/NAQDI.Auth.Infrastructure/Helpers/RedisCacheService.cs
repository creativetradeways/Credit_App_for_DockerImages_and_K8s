using CREDIT.Auth.Core;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Helpers
{
	public class RedisCacheService<T> : CREDIT.Auth.Core.Helpers.IRedisCacheService<T>
	{
		private readonly IConnectionMultiplexer _redis;
		private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        private readonly AuthAppSettingsConfiguration _settings;
        public RedisCacheService(IConnectionMultiplexer redis, AuthAppSettingsConfiguration settings)
		{
			_redis = redis ?? throw new ArgumentNullException(nameof(redis));
            _settings = settings;

        }

        public async Task<T> GetOrCreateAsync(
            string key,
            Func<Task<T>> factory,
            TimeSpan expiration)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException(nameof(key));
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));
            if (expiration <= TimeSpan.Zero)
                throw new ArgumentException("Expiration must be greater than zero", nameof(expiration));

            T value = default;

            // Initial Redis attempt
            value = await GetAsync(key);
            if (!EqualityComparer<T>.Default.Equals(value, default))
                return value;

            // Use lock to prevent cache stampede
            await _lock.WaitAsync();
            try
            {
                // Double-check Redis
                value = await GetAsync(key);
                if (!EqualityComparer<T>.Default.Equals(value, default))
                    return value;

                // Fetch from database
                Serilog.Log.Information("Redis cache miss or unavailable for key {Key}, fetching from database", key);
                value = await factory();
                if (value == null || (value is IEnumerable<object> e && !e.Any()))
                {
                    Serilog.Log.Warning("Database returned null or empty for key {Key}", key);
                    return value;
                }

                await SetAsync(key, value, expiration);

                return value;
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<bool> DeleteAsync(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException(nameof(key));

            try
            {
                var db = _redis.GetDatabase();
                var deleted = await db.KeyDeleteAsync(key);
                if (deleted)
                {
                    Serilog.Log.Information("Removed cache entry from Redis for key {Key}", key);
                }
                return deleted;
            }
            catch (Exception ex) when (ex is RedisConnectionException || ex is RedisTimeoutException)
            {
                Serilog.Log.Warning(ex, "Failed to remove from Redis for key {Key}", key);
                return false;
            }
        }
        public async Task<bool> KeyEixtsAsync(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException(nameof(key));

            try
            {
                var db = _redis.GetDatabase();
                var deleted = await db.KeyExistsAsync(key);
                
                return deleted;
            }
            catch (Exception ex) when (ex is RedisConnectionException || ex is RedisTimeoutException)
            {
                Serilog.Log.Warning(ex, "Failed to check Key existance in Redis for key {Key}", key);
                return false;
            }
        }

        public async Task<T> GetAsync(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException(nameof(key));

            try
            {
                var db = _redis.GetDatabase();
                var value = await db.StringGetAsync(key);
                if (value.HasValue)
                {
                    var cachedValue = JsonSerializer.Deserialize<T>(value);
                    Serilog.Log.Information("Redis cache hit for key {Key}", key);
                    return cachedValue;
                }
            }
            catch (Exception ex) when (ex is RedisConnectionException || ex is RedisTimeoutException)
            {
                Serilog.Log.Warning(ex, "Failed to access Redis for key {Key}, returning default value", key);
                return default;
            }

            return default;
        }

        public async Task SetAsync(string key, T value, TimeSpan expiration)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException(nameof(key));
            if (expiration <= TimeSpan.Zero)
                throw new ArgumentException("Expiration must be greater than zero", nameof(expiration));
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            try
            {
                var db = _redis.GetDatabase();
                var serializedValue = JsonSerializer.Serialize(value);
                await db.StringSetAsync(key, serializedValue, expiration);
                Serilog.Log.Information("Cached data in Redis for key {Key} with expiration {Expiration}", key, expiration);
            }
            catch (Exception ex) when (ex is RedisConnectionException || ex is RedisTimeoutException)
            {
                Serilog.Log.Warning(ex, "Failed to set cache in Redis for key {Key}", key);
            }
        }



        public async Task<bool> DeleteSessionKeysByPrefix(string passedKey)
        {
            try
            {

                var redisConfiguration = _settings.RedisSettings.ConnectionString.Split(':');


                var redis = ConnectionMultiplexer.Connect(redisConfiguration[0]); // Your Redis endpoint
                var server = redis.GetServer(redisConfiguration[0], int.Parse(redisConfiguration[1]));         // Redis host & port
                var db = redis.GetDatabase();

                string prefix = passedKey + "*";

                var keys = server.Keys(pattern: prefix).ToList();

                foreach (var key in keys)
                {
                    var deleted = await db.KeyDeleteAsync(key);

                    Serilog.Log.Information("Removed cache entry from Redis for key {Key}", key);
                }
                return true;
            }
            catch (Exception ex) when (ex is RedisConnectionException || ex is RedisTimeoutException)
            {
                Serilog.Log.Warning(ex, "Failed to set cache in Redis for key {Key}", passedKey);
                return false;
            }

        }

    }
}
