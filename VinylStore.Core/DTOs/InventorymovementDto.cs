using System;
using System.Collections.Generic;
using System.Text;

namespace VinylStore.Core.DTOs
{
    public class InventorymovementDto
    {
        public int Id { get; set; }

        public int VinylId { get; set; }

        public int? EmployeeId { get; set; }

        public int? SaleId { get; set; }

        public string MovementType { get; set; } = string.Empty;

        public int QuantityChange { get; set; }

        public int StockBefore { get; set; }

        public int StockAfter { get; set; }

        public string? Reason { get; set; }

        public DateTime MovementDate { get; set; }
    }
}
