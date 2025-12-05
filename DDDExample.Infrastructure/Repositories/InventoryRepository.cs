using DDDExample.Domain.Entities;
using DDDExample.Domain.Interfaces;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DDDExample.Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly IMongoCollection<Inventory> _collection;

        public InventoryRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Inventory>("Inventory");
        }

        public async Task<Inventory?> GetByProductIdAsync(Guid productId)
        {
            return await _collection.Find(i => i.ProductId == productId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Inventory>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task AddAsync(Inventory inventory)
        {
            await _collection.InsertOneAsync(inventory);
        }

        public async Task UpdateAsync(Inventory inventory)
        {
            await _collection.ReplaceOneAsync(i => i.Id == inventory.Id, inventory);
        }
    }
}
