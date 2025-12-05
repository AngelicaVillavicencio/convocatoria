using AutoMapper;
using DDDExample.Application.DTOs;
using DDDExample.Domain.Entities;
using DDDExample.Domain.Repositories;

namespace DDDExample.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repo;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(data);
        }

        public async Task<ProductDto> AddAsync(ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _repo.AddAsync(product);
            return _mapper.Map<ProductDto>(product);
        }


        // UPDATE (PUT)
        public async Task<ProductDto?> UpdateAsync(Guid id, ProductDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return null;

            // Mapea los nuevos datos al objeto existente
            _mapper.Map(dto, existing);

            await _repo.UpdateAsync(existing);
            return _mapper.Map<ProductDto>(existing);
        }

        //DELETE
        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return false;

            await _repo.DeleteAsync(id);
            return true;
        }
    }
}
