using System;
using System.Runtime.Caching;

namespace projekat1
{
    public static class CacheManager
    {
        private static MemoryCache cache = MemoryCache.Default;

        public static string Get(string key)
        {
            return cache.Get(key) as string;
        }

        public static void Put(string key, string data, int seconds = 300)
        {
            CacheItemPolicy policy = new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(seconds)
            };
            cache.Set(key, data, policy);
        }
    }
}
