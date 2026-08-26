//using Microsoft.Extensions.Caching.Distributed;
//using Microsoft.Extensions.Configuration;
//using Newtonsoft.Json;
//using System;
//using System.Threading.Tasks;
//using CREDIT.Core.Helpers;
//using StackExchange.Redis;
//using System.Collections.Generic;

//namespace CREDIT.Infrastructure.Helpers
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

//        public async Task<Type> GetOrCreate(object key, Type value, DateTime? expiration)
//        {
            

//            var cachedValue = await _cache.GetStringAsync(GetKey(key));
//            if (string.IsNullOrEmpty(cachedValue))
//            {
//                await Set(GetKey(key), value, expiration ?? DateTime.Now.AddDays(2));
//            }

//            return value;
//        }

//        public async Task Set(object key, Type value, DateTime expiration)
//        {
//            var timeSpan = expiration - DateTime.UtcNow;

//            await _cache.RemoveAsync(GetKey(key));

//            DistributedCacheEntryOptions options = new DistributedCacheEntryOptions()
//                    .SetAbsoluteExpiration(DateTime.Now.AddMinutes(5))
//                    .SetSlidingExpiration(TimeSpan.FromMinutes(3));

//            await _cache.SetStringAsync(GetKey(key), JsonConvert.SerializeObject(value));

//        }

//        public async Task Remove(object key)
//        {
//            await _cache.RemoveAsync(GetKey(key));
//        }

//        public async Task<Type > Get(object key)  
//        {
//            try
//            {
//                var cachedValue =await  _cache.GetStringAsync(GetKey(key));
//                if (string.IsNullOrEmpty(cachedValue))
//                {
//                    return default;
//                }
//                return JsonConvert.DeserializeObject<Type>(cachedValue);
//            }
//            catch (RedisConnectionException ex)
//            {
//                Serilog.Log.Error(ex,ex.ToString());
//                return default(Type);                
//            }
//        }

//        private string GetKey(object key)
//        {
//            //return _environment + "_" + key;
//            return key.ToString();
//        }
//    }
//}
