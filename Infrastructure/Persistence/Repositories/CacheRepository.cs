using Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class CacheRepository
        : ICacheRepository
    {

        private readonly IDatabase _database;

        public CacheRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        public async Task<string?> GetAsync(string key)
        {
            
            var result=await _database.StringGetAsync(key);
            if(result.IsNullOrEmpty) { return null; } 
         
            return result;

            
        }

        public async Task SetAsync(string key, object value, TimeSpan duration)
        {
            var redisValue = JsonSerializer.Serialize(value);
          await _database.StringSetAsync(key,redisValue,duration);
        }
    }
}
