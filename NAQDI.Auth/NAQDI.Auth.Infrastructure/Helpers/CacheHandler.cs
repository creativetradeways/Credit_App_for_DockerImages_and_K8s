//using Microsoft.Extensions.Caching.Distributed;
//using Microsoft.Extensions.Configuration;
//using CREDIT.Auth.Core.Helpers;
//using Newtonsoft.Json;
//using System;
//using System.Threading.Tasks;

//namespace CREDIT.Auth.Infrastructure.Helpers
//{
//    public class CacheHandler<Type> : ICacheHandler<Type>
//    {
//        private readonly IDistributedCache _cache;
//        private readonly string _environment;

//        public CacheHandler(IDistributedCache cache, IConfiguration configuration)
//        {
//            _cache = cache;
//            _environment = configuration.GetValue<string>("environment");
//            if (string.IsNullOrEmpty(_environment))
//            {
//                _environment = "local";
//            }

//        }

//        public async Task<Type> GetOrCreate(object key, Type value, int expiration)
//        {
//            var cachedValue = await _cache.GetStringAsync(GetKey(key));
//            if (string.IsNullOrEmpty(cachedValue))
//            {
//                await Set(GetKey(key), value, expiration);
//            }
//            else
//            {
//                await _cache.RefreshAsync(GetKey(key));
//            }

//            return value;
//        }

//        public async Task Set(object key, Type value, int mints)
//        {

//            await _cache.RemoveAsync(GetKey(key));

//            var options = new DistributedCacheEntryOptions(); // create options object
//            options.SetSlidingExpiration(TimeSpan.FromMinutes(mints));


//            await _cache.SetStringAsync(GetKey(key), JsonConvert.SerializeObject(value));

//        }

//        public async Task Remove(object key)
//        {
//            await _cache.RemoveAsync(GetKey(key));
//        }

//        public async Task<Type> Get(object key)
//        {
//            var cachedValue = await _cache.GetStringAsync(GetKey(key));
//            if (string.IsNullOrEmpty(cachedValue))
//            {
//                return default;
//            }
//            await _cache.RefreshAsync(GetKey(key));
//            return JsonConvert.DeserializeObject<Type>(cachedValue);
//        }

//        private string GetKey(object key)
//        {
//            //return _environment + "_" + key;
//            return key.ToString();
//        }
//    }
//}
