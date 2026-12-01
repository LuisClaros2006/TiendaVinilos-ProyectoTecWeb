using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.Entities;

namespace VinylStore.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Employee?> AuthenticateAsync(
            string email,
            string password);

        Task<bool> BootstrapAdminAsync(
            int employeeId,
            string password);

        Task<bool> SetEmployeePasswordAsync(
            int employeeId,
            string password);
    }
}
