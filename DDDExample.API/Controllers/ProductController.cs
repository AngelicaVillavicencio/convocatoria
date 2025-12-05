using Microsoft.AspNetCore.Mvc;
using DDDExample.Application.Services;
using DDDExample.Application.DTOs;

namespace DDDExample.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Post(ProductDto dto) =>
            Ok(await _service.AddAsync(dto));

                [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, ProductDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? Ok("Producto eliminado") : NotFound();
        }      

    }

    
}
