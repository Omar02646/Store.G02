using Domain.Contracts;
using Domain.Models;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;

        public BasketRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
            var data = await _database.StringGetAsync(basketId);

            // Returns null if key doesn't exist, satisfying all code paths
            return data.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(data!);
        }

        public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket basket, TimeSpan? ttl = null)
        {
            var serialized = JsonSerializer.Serialize(basket);
            var expiry = ttl ?? TimeSpan.FromDays(30);

            var created = await _database.StringSetAsync(basket.Id, serialized, expiry);

            // Return null if the set operation failed, satisfying all code paths
            if (!created) return null;

            return await GetBasketAsync(basket.Id);
        }

        public async Task<bool> DeleteBasketAsync(string basketId)
        {
            // Always returns a value — true if deleted, false if key didn't exist
            return await _database.KeyDeleteAsync(basketId);
        }
    }
}