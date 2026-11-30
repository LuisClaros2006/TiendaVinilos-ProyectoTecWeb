using System;
using System.Collections.Generic;
using System.Text;

namespace VinylStore.Core.DTOs
{
    public class InventoryStockDto
    {
        public int VinylId { get; set; }

        public string Sku { get; set; } = string.Empty;

        public string Format { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public bool IsActive { get; set; }
    }
}
