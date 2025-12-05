using AutoMapper;
using DDDExample.Application.DTOs;
using DDDExample.Domain.Entities;
using DDDExample.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DDDExample.Application.Services
{
    public class InventoryService
    {
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IMapper _mapper;

        public InventoryService(IInventoryRepository repo, IMapper mapper)
        {
            _inventoryRepo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InventoryDto>> GetAllAsync()
        {
            var data = await _inventoryRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<InventoryDto>>(data);
        }

        public async Task UpdateInventoryAsync(InventoryUpdateDto dto)
        {
            var existing = await _inventoryRepo.GetByProductIdAsync(dto.ProductId);

            if (existing == null)
            {
                var newRecord = new Inventory
                {
                    Id = null,
                    ProductId = dto.ProductId,
                    Quantity = dto.QuantityChange > 0 ? dto.QuantityChange : 0
                };

                await _inventoryRepo.AddAsync(newRecord);
                return;
            }

            // Si existe, actualizar cantidad
            existing.Quantity += dto.QuantityChange;

            if (existing.Quantity < 0)
                existing.Quantity = 0;

            await _inventoryRepo.UpdateAsync(existing);
        }
    }
}
