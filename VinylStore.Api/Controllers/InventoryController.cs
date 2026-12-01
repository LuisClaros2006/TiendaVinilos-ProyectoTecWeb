using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using VinylStore.Api.Response;
using VinylStore.Core.DTOs;
using VinylStore.Core.Entities;
using VinylStore.Core.Exceptions;
using VinylStore.Services.Interfaces;
using VinylStore.Services.Validators;
using Microsoft.AspNetCore.Authorization;

namespace VinylStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly IMapper _mapper;
        private readonly InventarioInicialDtoValidator _initialValidator;
        private readonly RestockInventarioDtoValidator _restockValidator;
        private readonly AjusteInventarioDtoValidator _adjustmentValidator;

        public InventoryController(
            IInventoryService inventoryService,
            IMapper mapper,
            InventarioInicialDtoValidator initialValidator,
            RestockInventarioDtoValidator restockValidator,
            AjusteInventarioDtoValidator adjustmentValidator)
        {
            _inventoryService = inventoryService;
            _mapper = mapper;
            _initialValidator = initialValidator;
            _restockValidator = restockValidator;
            _adjustmentValidator = adjustmentValidator;
        }

        #region Dto-AutoMapper

        // Consultar existencias generales
        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpGet("dto/mapper/stock")]
        public async Task<IActionResult> GetAllStockDtoMapper()
        {
            var vinyls =
                await _inventoryService.GetAllStockAsync();

            var result =
                _mapper.Map<IEnumerable<InventoryStockDto>>(vinyls);

            return Ok(
                new ApiResponse<IEnumerable<InventoryStockDto>>(result));
        }

        // Consultar existencias por vinilo
        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpGet("dto/mapper/stock/{vinylId:int}")]
        public async Task<IActionResult> GetStockByIdDtoMapper(
            int vinylId)
        {
            var vinyl =
                await _inventoryService.GetStockByIdAsync(vinylId);

            if (vinyl == null)
            {
                throw new BusinessException(
                    "El vinilo no existe.",
                    HttpStatusCode.NotFound);
            }

            var result =
                _mapper.Map<InventoryStockDto>(vinyl);

            return Ok(new ApiResponse<InventoryStockDto>(result));
        }

        // Consultar historial general
        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpGet("dto/mapper/movements")]
        public async Task<IActionResult> GetAllMovementsDtoMapper()
        {
            var movements =
                await _inventoryService.GetAllMovementsAsync();

            var result =
                _mapper.Map<IEnumerable<InventorymovementDto>>(movements);

            return Ok(
                new ApiResponse<IEnumerable<InventorymovementDto>>(result));
        }

        // Consultar historial de un vinilo
        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpGet("dto/mapper/movements/vinyl/{vinylId:int}")]
        public async Task<IActionResult> GetMovementsByVinylDtoMapper(
            int vinylId)
        {
            var movements = await _inventoryService
                .GetMovementsByVinylIdAsync(vinylId);

            var result =
                _mapper.Map<IEnumerable<InventorymovementDto>>(movements);

            return Ok(
                new ApiResponse<IEnumerable<InventorymovementDto>>(result));
        }

        // Consultar movimiento por ID
        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpGet("dto/mapper/movements/{id:int}")]
        public async Task<IActionResult> GetMovementByIdDtoMapper(
            int id)
        {
            var movement =
                await _inventoryService.GetMovementByIdAsync(id);

            if (movement == null)
            {
                throw new BusinessException(
                    "El movimiento no existe.",
                    HttpStatusCode.NotFound);
            }

            var result =
                _mapper.Map<InventorymovementDto>(movement);

            return Ok(new ApiResponse<InventorymovementDto>(result));
        }

        // Registrar inventario inicial
        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpPost("dto/mapper/initial")]
        public async Task<IActionResult> RegisterInitialDtoMapper(
            [FromBody] InventoryOperationDto operation)
        {
            var validation =
                await _initialValidator.ValidateAsync(operation);

            ValidateResult(validation);

            var movement =
                await _inventoryService.RegisterInitialAsync(operation);

            var result =
                _mapper.Map<InventorymovementDto>(movement);

            return CreatedAtAction(
                nameof(GetMovementByIdDtoMapper),
                new { id = movement.Id },
                result);
        }

        // Registrar reposición
        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpPost("dto/mapper/restock")]
        public async Task<IActionResult> RegisterRestockDtoMapper(
            [FromBody] InventoryOperationDto operation)
        {
            var validation =
                await _restockValidator.ValidateAsync(operation);

            ValidateResult(validation);

            var movement =
                await _inventoryService.RegisterRestockAsync(operation);

            var result =
                _mapper.Map<InventorymovementDto>(movement);

            return CreatedAtAction(
                nameof(GetMovementByIdDtoMapper),
                new { id = movement.Id },
                result);
        }

        // Registrar ajuste
        [Authorize(Roles = "ADMIN,EMPLOYEE")]
        [HttpPost("dto/mapper/adjustment")]
        public async Task<IActionResult> RegisterAdjustmentDtoMapper(
            [FromBody] InventoryOperationDto operation)
        {
            var validation =
                await _adjustmentValidator.ValidateAsync(operation);

            ValidateResult(validation);

            var movement =
                await _inventoryService.RegisterAdjustmentAsync(operation);

            var result =
                _mapper.Map<InventorymovementDto>(movement);

            return CreatedAtAction(
                nameof(GetMovementByIdDtoMapper),
                new { id = movement.Id },
                result);
        }

        // Validaciones del DTO
        private static void ValidateResult(
            FluentValidation.Results.ValidationResult result)
        {
            if (!result.IsValid)
            {
                throw new BusinessException(
                    "Error de validación.",
                    details: result.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    }).ToList());
            }
        }

        #endregion
    }
}
