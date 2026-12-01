using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.Entities;

namespace VinylStore.Core.Interfaces
{
    public interface IAuthRepository
    {
        Task<Employee?> GetByEmailAsync(string email);

        Task<Employee?> GetByIdAsync(int employeeId);

        Task<bool> HasInitializedAdminAsync();

        Task SetPasswordHashAsync(
            Employee employee,
            string passwordHash);
    }
}
