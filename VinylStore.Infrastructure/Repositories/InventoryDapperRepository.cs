using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.DTOs;
using VinylStore.Core.Interfaces;
using VinylStore.Infrastructure.Queries;

namespace VinylStore.Infrastructure.Repositories
{
    public class InventoryDapperRepository
        : IInventoryDapperRepository
    {
        private readonly IDapperContext _dapper;

        public InventoryDapperRepository(
            IDapperContext dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<InventoryDapperDto>>
            GetActiveStockAsync(int limit, int minStock)
        {
            return await _dapper.QueryAsync<InventoryDapperDto>(
                InventoryQueries.GetActiveStock,
                new
                {
                    Limit = limit,
                    MinStock = minStock
                });
        }
    }
}
