using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.DTOs;
using VinylStore.Core.Entities;

namespace VinylStore.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<IEnumerable<Vinyl>> GetAllStockAsync();

        Task<Vinyl?> GetStockByIdAsync(int vinylId);

        Task<IEnumerable<Inventorymovement>>
            GetAllMovementsAsync();

        Task<IEnumerable<Inventorymovement>>
            GetMovementsByVinylIdAsync(int vinylId);

        Task<Inventorymovement?>
            GetMovementByIdAsync(int id);

        Task<Inventorymovement> RegisterInitialAsync(
            InventoryOperationDto operation);

        Task<Inventorymovement> RegisterRestockAsync(
            InventoryOperationDto operation);

        Task<Inventorymovement> RegisterAdjustmentAsync(
            InventoryOperationDto operation);
    }
}
