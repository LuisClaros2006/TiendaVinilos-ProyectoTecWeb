using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.Entities;
using VinylStore.Core.Interfaces;
using VinylStore.Services.Interfaces;

namespace VinylStore.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly IPasswordService _passwordService;

        public AuthService(
            IAuthRepository repository,
            IPasswordService passwordService)
        {
            _repository = repository;
            _passwordService = passwordService;
        }

        public async Task<Employee?> AuthenticateAsync(
            string email,
            string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
                return null;

            var employee = await _repository.GetByEmailAsync(
                email.Trim().ToLowerInvariant());

            if (employee == null ||
                employee.IsActive != true ||
                string.IsNullOrWhiteSpace(employee.PasswordHash) ||
                (employee.Role != "ADMIN" &&
                 employee.Role != "EMPLOYEE"))
                return null;

            bool valid = _passwordService.Verify(
                employee.PasswordHash,
                password);

            return valid ? employee : null;
        }

        public async Task<bool> BootstrapAdminAsync(
            int employeeId,
            string password)
        {
            if (await _repository.HasInitializedAdminAsync())
                return false;

            var employee =
                await _repository.GetByIdAsync(employeeId);

            if (employee == null ||
                employee.IsActive != true ||
                employee.Role != "ADMIN" ||
                !string.IsNullOrEmpty(employee.PasswordHash))
                return false;

            string hash = _passwordService.Hash(password);

            await _repository.SetPasswordHashAsync(
                employee,
                hash);

            return true;
        }

        public async Task<bool> SetEmployeePasswordAsync(
            int employeeId,
            string password)
        {
            var employee =
                await _repository.GetByIdAsync(employeeId);

            if (employee == null ||
                employee.IsActive != true)
                return false;

            string hash = _passwordService.Hash(password);

            await _repository.SetPasswordHashAsync(
                employee,
                hash);

            return true;
        }
    }
}
