using System;
using System.Collections.Generic;
using System.Text;

namespace VinylStore.Core.DTOs
{
    public class BootstrapAdminDto
    {
        public int EmployeeId { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}
