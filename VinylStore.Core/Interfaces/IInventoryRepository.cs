using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.Entities;

namespace VinylStore.Core.Interfaces
{
    public interface IInventoryRepository
    {
        Task<IEnumerable<Vinyl>> GetAllStockAsync();

        Task<Vinyl?> GetStockByIdAsync(int vinylId);

        Task<Vinyl?> GetVinylForUpdateAsync(int vinylId);

        Task<bool> HasMovementsForVinylAsync(int vinylId);

        Task<IEnumerable<Inventorymovement>>
            GetAllMovementsAsync();

        Task<IEnumerable<Inventorymovement>>
            GetMovementsByVinylIdAsync(int vinylId);

        Task<Inventorymovement?>
            GetMovementByIdAsync(int id);
    }
}
