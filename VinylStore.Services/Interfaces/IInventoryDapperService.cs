using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.DTOs;

namespace VinylStore.Services.Interfaces
{
    public interface IInventoryDapperService
    {
        Task<IEnumerable<InventoryDapperDto>>
            GetActiveStockAsync(int limit, int minStock);
    }
}
