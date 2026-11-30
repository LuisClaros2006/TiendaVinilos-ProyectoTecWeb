using System;
using System.Collections.Generic;
using System.Text;

using System.Net;
using VinylStore.Core.DTOs;
using VinylStore.Core.Entities;
using VinylStore.Core.Exceptions;
using VinylStore.Core.Interfaces;
using VinylStore.Services.Interfaces;

namespace VinylStore.Services.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;

        private readonly IBaseRepository<Vinyl> _vinylRepository;

        private readonly IBaseRepository<Employee> _employeeRepository;

        private readonly IBaseRepository<Inventorymovement>
            _movementRepository;

        private readonly IUnitOfWork _unitOfWork;

        public InventoryService(
            IInventoryRepository inventoryRepository,
            IBaseRepository<Vinyl> vinylRepository,
            IBaseRepository<Employee> employeeRepository,
            IBaseRepository<Inventorymovement> movementRepository,
            IUnitOfWork unitOfWork)
        {
            _inventoryRepository = inventoryRepository;
            _vinylRepository = vinylRepository;
            _employeeRepository = employeeRepository;
            _movementRepository = movementRepository;
            _unitOfWork = unitOfWork;
        }

        // Consultar existencias generales
        public async Task<IEnumerable<Vinyl>> GetAllStockAsync()
        {
            return await _inventoryRepository.GetAllStockAsync();
        }

        // Consultar existencias por vinilo
        public async Task<Vinyl?> GetStockByIdAsync(int vinylId)
        {
            ValidateId(vinylId);

            return await _inventoryRepository
                .GetStockByIdAsync(vinylId);
        }

        // Consultar historial general
        public async Task<IEnumerable<Inventorymovement>>
            GetAllMovementsAsync()
        {
            return await _inventoryRepository
                .GetAllMovementsAsync();
        }

        // Consultar historial por vinilo
        public async Task<IEnumerable<Inventorymovement>>
            GetMovementsByVinylIdAsync(int vinylId)
        {
            ValidateId(vinylId);

            var vinyl = await _inventoryRepository
                .GetStockByIdAsync(vinylId);

            if (vinyl == null)
            {
                throw new BusinessException(
                    "El vinilo no existe.",
                    HttpStatusCode.NotFound);
            }

            return await _inventoryRepository
                .GetMovementsByVinylIdAsync(vinylId);
        }

        // Consultar movimiento por ID
        public async Task<Inventorymovement?>
            GetMovementByIdAsync(int id)
        {
            ValidateId(id);

            return await _inventoryRepository
                .GetMovementByIdAsync(id);
        }

        // Registrar inventario inicial
        public async Task<Inventorymovement> RegisterInitialAsync(
            InventoryOperationDto operation)
        {
            return await RegisterMovementAsync(
                operation, "INITIAL");
        }

        // Registrar reposición
        public async Task<Inventorymovement> RegisterRestockAsync(
            InventoryOperationDto operation)
        {
            return await RegisterMovementAsync(
                operation, "RESTOCK");
        }

        // Registrar ajuste
        public async Task<Inventorymovement> RegisterAdjustmentAsync(
            InventoryOperationDto operation)
        {
            return await RegisterMovementAsync(
                operation, "ADJUSTMENT");
        }

        // Método común para operaciones de inventario
        private async Task<Inventorymovement> RegisterMovementAsync(
            InventoryOperationDto operation,
            string movementType)
        {
            if (operation == null)
            {
                throw new BusinessException(
                    "Los datos de inventario son obligatorios.");
            }

            if (operation.VinylId <= 0 ||
                operation.EmployeeId <= 0)
            {
                throw new BusinessException(
                    "Debe seleccionar un vinilo y un empleado válidos.");
            }

            if (string.IsNullOrWhiteSpace(operation.Reason) ||
                operation.Reason.Trim().Length > 250)
            {
                throw new BusinessException(
                    "El motivo es obligatorio y no puede superar " +
                    "250 caracteres.");
            }

            if (movementType != "INITIAL" &&
                movementType != "RESTOCK" &&
                movementType != "ADJUSTMENT")
            {
                throw new BusinessException(
                    "Tipo de movimiento no permitido.");
            }

            if (movementType == "ADJUSTMENT")
            {
                if (operation.Quantity == 0)
                {
                    throw new BusinessException(
                        "El ajuste no puede tener cantidad cero.");
                }
            }
            else if (operation.Quantity <= 0)
            {
                throw new BusinessException(
                    "La cantidad debe ser mayor que cero.");
            }

            Inventorymovement? createdMovement = null;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                // Validar empleado responsable
                var employee = await _employeeRepository
                    .GetById(operation.EmployeeId);

                if (employee == null || employee.IsActive != true)
                {
                    throw new BusinessException(
                        "El empleado no existe o está desactivado.");
                }

                // Bloquear el vinilo antes de consultar su stock
                var vinyl = await _inventoryRepository
                    .GetVinylForUpdateAsync(operation.VinylId);

                if (vinyl == null)
                {
                    throw new BusinessException(
                        "El vinilo no existe.",
                        HttpStatusCode.NotFound);
                }

                if (vinyl.IsActive != true)
                {
                    throw new BusinessException(
                        "No se puede modificar el inventario " +
                        "de un vinilo desactivado.");
                }

                // Inventario inicial: solo antes del primer movimiento
                if (movementType == "INITIAL")
                {
                    if (vinyl.Stock != 0)
                    {
                        throw new BusinessException(
                            "El inventario inicial requiere stock cero.");
                    }

                    bool hasMovements = await _inventoryRepository
                        .HasMovementsForVinylAsync(vinyl.Id);

                    if (hasMovements)
                    {
                        throw new BusinessException(
                            "El vinilo ya tiene historial de inventario. " +
                            "Utilice una reposición o un ajuste.");
                    }
                }

                int stockBefore = vinyl.Stock;

                // Calcular usando long para detectar desbordamientos
                long calculatedStock =
                    (long)stockBefore + operation.Quantity;

                if (calculatedStock < 0)
                {
                    throw new BusinessException(
                        "La operación dejaría el stock negativo.");
                }

                if (calculatedStock > int.MaxValue)
                {
                    throw new BusinessException(
                        "La cantidad supera el máximo permitido.");
                }

                int stockAfter = (int)calculatedStock;

                // Actualizar existencias
                vinyl.Stock = stockAfter;

                await _vinylRepository.Update(vinyl);

                // Registrar movimiento histórico
                createdMovement = new Inventorymovement
                {
                    VinylId = vinyl.Id,
                    EmployeeId = employee.Id,
                    SaleId = null,
                    MovementType = movementType,
                    QuantityChange = operation.Quantity,
                    StockBefore = stockBefore,
                    StockAfter = stockAfter,
                    Reason = operation.Reason.Trim(),
                    MovementDate = DateTime.Now
                };

                await _movementRepository.Add(createdMovement);
            });

            return createdMovement!;
        }

        private static void ValidateId(int id)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.");
            }
        }
    }
}
