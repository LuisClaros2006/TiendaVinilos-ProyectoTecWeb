using System;
using System.Collections.Generic;
using System.Text;

namespace VinylStore.Core.DTOs
{
    public class InventoryOperationDto
    {
        public int VinylId { get; set; }

        public int EmployeeId { get; set; }

        public int Quantity { get; set; }

        public string? Reason { get; set; }
    }
}
