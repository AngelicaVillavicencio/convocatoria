using Microsoft.AspNetCore.Mvc;
using DDDExample.Application.Services;
using DDDExample.Application.DTOs;

namespace DDDExample.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly InventoryService _service;

        public InventoryController(InventoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateInventory(InventoryUpdateDto dto)
        {
            await _service.UpdateInventoryAsync(dto);
            return Ok(new { message = "Inventario actualizado" });
        }
    }
}
