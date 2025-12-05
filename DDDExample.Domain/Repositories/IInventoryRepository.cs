using DDDExample.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DDDExample.Domain.Interfaces
{
    public interface IInventoryRepository
    {
        Task<Inventory?> GetByProductIdAsync(Guid productId);
        Task<IEnumerable<Inventory>> GetAllAsync();
        Task AddAsync(Inventory inventory);
        Task UpdateAsync(Inventory inventory);
    }
}
