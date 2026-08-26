using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Helpers;

namespace NAQDI.PropertyLoan.Infrastructure.Helpers
{
    public class CacheHandler<TYpe> : ICacheHandler<TYpe>
    {
        private readonly IDistributedCache _cache;
        private readonly string _environment;

        public CacheHandler(IDistributedCache cache, IConfiguration configuration)
        {
            _cache = cache;
            _environment = configuration.GetValue<string>("environment");
            if (string.IsNullOrEmpty(_environment))
            {
                _environment = "local";
            }

        }

        public async Task<TYpe> GetOrCreate(object key, TYpe value, DateTime? expiration)
        {
            var cachedValue = await _cache.GetStringAsync(GetKey(key));
            if (string.IsNullOrEmpty(cachedValue))
            {
                await Set(GetKey(key), value, expiration ?? DateTime.Now.AddDays(2));
            }

            return value;
        }

        public async Task Set(object key, TYpe value, DateTime expiration)
        {
            var timeSpan = expiration - DateTime.UtcNow;

            await _cache.RemoveAsync(GetKey(key));

            DistributedCacheEntryOptions options = new DistributedCacheEntryOptions()
                    .SetAbsoluteExpiration(DateTime.Now.AddMinutes(5))
                    .SetSlidingExpiration(TimeSpan.FromMinutes(3));

            await _cache.SetStringAsync(GetKey(key), JsonConvert.SerializeObject(value));

        }

        public async Task Remove(object key)
        {
            await _cache.RemoveAsync(GetKey(key));
        }

        public async Task<TYpe> Get(object key)
        {
            var cachedValue = await _cache.GetStringAsync(GetKey(key));
            if (string.IsNullOrEmpty(cachedValue))
            {
                return default;
            }
            return JsonConvert.DeserializeObject<TYpe>(cachedValue);
        }

        private string GetKey(object key)
        {
            //return _environment + "_" + key;
            return key.ToString();
        }
    }
}
