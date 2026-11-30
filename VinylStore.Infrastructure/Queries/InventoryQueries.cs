using System;
using System.Collections.Generic;
using System.Text;

namespace VinylStore.Infrastructure.Queries
{
    public static class InventoryQueries
    {
        public const string GetActiveStock = @"
            SELECT
                v.id AS VinylId,
                v.Sku AS Sku,
                v.Format AS Format,
                v.Price AS Price,
                v.Stock AS Stock
            FROM vinyl v
            WHERE v.IsActive = 1
              AND v.Stock >= @MinStock
            ORDER BY v.id ASC
            LIMIT @Limit;";
    }
}
