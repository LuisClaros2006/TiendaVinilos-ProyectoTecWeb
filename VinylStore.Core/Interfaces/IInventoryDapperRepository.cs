using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.DTOs;

namespace VinylStore.Core.Interfaces
{
    public interface IInventoryDapperRepository
    {
        Task<IEnumerable<InventoryDapperDto>>
            GetActiveStockAsync(int limit, int minStock);
    }
}
