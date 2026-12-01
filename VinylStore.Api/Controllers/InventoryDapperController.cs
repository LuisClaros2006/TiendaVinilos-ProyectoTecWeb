using Microsoft.AspNetCore.Mvc;
using VinylStore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace VinylStore.Api.Controllers
{
    [ApiController]
    [Route("api/inventory/dapper")]
    public class InventoryDapperController : ControllerBase
    {
        private readonly IInventoryDapperService _service;

        public InventoryDapperController(
            IInventoryDapperService service)
        {
            _service = service;
        }

        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpGet("stock")]
        public async Task<IActionResult> GetStock(
            [FromQuery] int limit = 10,
            [FromQuery] int minStock = 0)
        {
            if (limit < 1 || limit > 100)
            {
                return BadRequest(new
                {
                    message = "El límite debe estar entre 1 y 100."
                });
            }

            if (minStock < 0)
            {
                return BadRequest(new
                {
                    message = "El stock mínimo no puede ser negativo."
                });
            }

            var stock = await _service.GetActiveStockAsync(
                limit,
                minStock);

            return Ok(new
            {
                data = stock
            });
        }
    }
}
