
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using VinylStore.Core.DTOs;
using VinylStore.Core.Entities;
using VinylStore.Services.Interfaces;

namespace VinylStore.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public AuthController(
            IAuthService authService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _authService = authService;
            _configuration = configuration;
            _environment = environment;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto dto)
        {
            var employee = await _authService.AuthenticateAsync(
                dto.Email,
                dto.Password);

            if (employee == null)
            {
                return Unauthorized(new
                {
                    message = "Credenciales incorrectas."
                });
            }

            string token = GenerateToken(employee);

            int expirationMinutes =
                _configuration.GetValue<int>(
                    "Authentication:ExpirationMinutes", 30);

            return Ok(new
            {
                token,
                tokenType = "Bearer",
                expiresIn = expirationMinutes * 60,
                employeeId = employee.Id,
                employeeName =
                    $"{employee.FirstName} {employee.LastName}",
                role = employee.Role
            });
        }

        [AllowAnonymous]
        [HttpPost("bootstrap")]
        public async Task<IActionResult> Bootstrap(
            [FromBody] BootstrapAdminDto dto)
        {
            if (!_environment.IsDevelopment())
                return NotFound();

            string? expectedKey =
                _configuration["Authentication:BootstrapKey"];

            string providedKey =
                Request.Headers["X-Bootstrap-Key"].ToString();

            if (string.IsNullOrWhiteSpace(expectedKey) ||
                string.IsNullOrWhiteSpace(providedKey))
                return Unauthorized();

            byte[] expectedBytes =
                Encoding.UTF8.GetBytes(expectedKey);

            byte[] providedBytes =
                Encoding.UTF8.GetBytes(providedKey);

            if (!CryptographicOperations.FixedTimeEquals(
                expectedBytes, providedBytes))
                return Unauthorized();

            if (!ValidPassword(dto.Password) ||
                dto.EmployeeId <= 0)
            {
                return BadRequest(new
                {
                    message =
                        "Se requiere un empleado válido y una contraseña de 12 a 128 caracteres."
                });
            }

            bool created = await _authService.BootstrapAdminAsync(
                dto.EmployeeId,
                dto.Password);

            if (!created)
            {
                return Conflict(new
                {
                    message =
                        "No es posible inicializar el administrador."
                });
            }

            return Ok(new
            {
                message =
                    "Contraseña del administrador inicializada."
            });
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost("employees/{employeeId:int}/password")]
        public async Task<IActionResult> SetEmployeePassword(
            int employeeId,
            [FromBody] SetEmployeePasswordDto dto)
        {
            if (!ValidPassword(dto.Password) ||
                employeeId <= 0)
            {
                return BadRequest(new
                {
                    message =
                        "Se requiere un empleado válido y una contraseña de 12 a 128 caracteres."
                });
            }

            bool updated =
                await _authService.SetEmployeePasswordAsync(
                    employeeId,
                    dto.Password);

            if (!updated)
            {
                return NotFound(new
                {
                    message =
                        "No existe un empleado activo con ese ID."
                });
            }

            return NoContent();
        }

        private static bool ValidPassword(string? password)
        {
            return password != null
                && !string.IsNullOrWhiteSpace(password)
                && password.Length >= 12
                && password.Length <= 128;
        }

        private string GenerateToken(Employee employee)
        {
            string secret =
                _configuration["Authentication:SecretKey"]
                ?? throw new InvalidOperationException(
                    "No se configuró la clave JWT.");

            string issuer =
                _configuration["Authentication:Issuer"]
                ?? throw new InvalidOperationException(
                    "No se configuró Issuer.");

            string audience =
                _configuration["Authentication:Audience"]
                ?? throw new InvalidOperationException(
                    "No se configuró Audience.");

            int minutes = _configuration.GetValue<int>(
                "Authentication:ExpirationMinutes", 30);

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secret));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    employee.Id.ToString()),

                new Claim(
                    ClaimTypes.NameIdentifier,
                    employee.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    $"{employee.FirstName} {employee.LastName}"),

                new Claim(
                    ClaimTypes.Email,
                    employee.Email),

                new Claim(
                    ClaimTypes.Role,
                    employee.Role),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(minutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
