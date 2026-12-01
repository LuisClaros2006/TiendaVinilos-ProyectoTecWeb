using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using VinylStore.Core.Entities;
using VinylStore.Core.Interfaces;
using VinylStore.Infrastructure.Data;

namespace VinylStore.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly VinylStoreContext _context;

        public AuthRepository(VinylStoreContext context)
        {
            _context = context;
        }

        public async Task<Employee?> GetByEmailAsync(
            string email)
        {
            return await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e =>
                    e.Email == email);
        }

        public async Task<Employee?> GetByIdAsync(
            int employeeId)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e =>
                    e.Id == employeeId);
        }

        public async Task<bool> HasInitializedAdminAsync()
        {
            return await _context.Employees.AnyAsync(e =>
                e.IsActive == true &&
                e.Role == "ADMIN" &&
                e.PasswordHash != null &&
                e.PasswordHash != "");
        }

        public async Task SetPasswordHashAsync(
            Employee employee,
            string passwordHash)
        {
            employee.PasswordHash = passwordHash;
            await _context.SaveChangesAsync();
        }
    }
}
