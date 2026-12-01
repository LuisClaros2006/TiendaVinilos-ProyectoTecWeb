using Microsoft.EntityFrameworkCore;
using VinylStore.Core.Interfaces;
using VinylStore.Infrastructure.Data;
using VinylStore.Infrastructure.Mappings;
using VinylStore.Infrastructure.Repositories;
using VinylStore.Services.Interfaces;
using VinylStore.Services.Services;
using VinylStore.Services.Validators;
using VinylStore.Api.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;


namespace VinylStore.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configurar la BD MySql
            var connectionString = builder.Configuration.GetConnectionString("ConnectionMySql");
            builder.Services.AddDbContext<VinylStoreContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
            #endregion

            // Add services to the container.
            builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            builder.Services.AddScoped<ISaleRepository, SaleRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

            // IServices y Services
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IArtistService, ArtistService>();
            builder.Services.AddScoped<IGenreService, GenreService>();
            builder.Services.AddScoped<IAlbumService, AlbumService>();
            builder.Services.AddScoped<IVinylService, VinylService>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<ISaleService, SaleService>();
            builder.Services.AddScoped<IInventoryService, InventoryService>();

            // Dapper
            builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
            builder.Services.AddScoped<IDapperContext, DapperContext>();

            builder.Services.AddScoped<IInventoryDapperRepository, InventoryDapperRepository>();
            builder.Services.AddScoped<IInventoryDapperService, InventoryDapperService>();

            // JWT - Autenticación de empleados
            builder.Services.AddScoped<IAuthRepository, AuthRepository>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddSingleton<IPasswordService, PasswordService>();

            // builder.Services.AddControllers();
            builder.Services.AddControllers(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            });

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Automapper
            builder.Services.AddAutoMapper(typeof(CustomerProfile).Assembly);

            // Validators
            builder.Services.AddScoped<CustomerDtoValidator>();
            builder.Services.AddScoped<CrearCustomerDtoValidator>();
            builder.Services.AddScoped<ActualizarCustomerDtoValidator>();

            builder.Services.AddScoped<ArtistDtoValidator>();
            builder.Services.AddScoped<CrearArtistDtoValidator>();
            builder.Services.AddScoped<ActualizarArtistDtoValidator>();

            builder.Services.AddScoped<GenreDtoValidator>();
            builder.Services.AddScoped<CrearGenreDtoValidator>();
            builder.Services.AddScoped<ActualizarGenreDtoValidator>();

            builder.Services.AddScoped<AlbumDtoValidator>();
            builder.Services.AddScoped<CrearAlbumDtoValidator>();
            builder.Services.AddScoped<ActualizarAlbumDtoValidator>();

            builder.Services.AddScoped<VinylDtoValidator>();
            builder.Services.AddScoped<CrearVinylDtoValidator>();
            builder.Services.AddScoped<ActualizarVinylDtoValidator>();

            builder.Services.AddScoped<EmployeeDtoValidator>();
            builder.Services.AddScoped<CrearEmployeeDtoValidator>();
            builder.Services.AddScoped<ActualizarEmployeeDtoValidator>();

            builder.Services.AddScoped<SaleDtoValidator>();
            builder.Services.AddScoped<CrearSaleDtoValidator>();

            builder.Services.AddScoped<OperacionInventarioDtoValidator>();
            builder.Services.AddScoped<InventarioInicialDtoValidator>();
            builder.Services.AddScoped<RestockInventarioDtoValidator>();
            builder.Services.AddScoped<AjusteInventarioDtoValidator>();

            // Configuración JWT
            var jwtSecret =
                builder.Configuration["Authentication:SecretKey"]
                ?? throw new InvalidOperationException(
                    "Falta Authentication:SecretKey.");

            var jwtIssuer =
                builder.Configuration["Authentication:Issuer"]
                ?? throw new InvalidOperationException(
                    "Falta Authentication:Issuer.");

            var jwtAudience =
                builder.Configuration["Authentication:Audience"]
                ?? throw new InvalidOperationException(
                    "Falta Authentication:Audience.");

            var jwtExpiration =
                builder.Configuration.GetValue<int>(
                    "Authentication:ExpirationMinutes", 30);

            if (Encoding.UTF8.GetByteCount(jwtSecret) < 32 ||
                jwtExpiration < 1 ||
                jwtExpiration > 1440)
            {
                throw new InvalidOperationException(
                    "La configuración JWT es inválida.");
            }

            builder.Services
                .AddAuthentication(
                    JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;

                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,

                            ValidIssuer = jwtIssuer,
                            ValidAudience = jwtAudience,

                            IssuerSigningKey =
                                new SymmetricSecurityKey(
                                    Encoding.UTF8.GetBytes(jwtSecret)),

                            NameClaimType = ClaimTypes.Name,
                            RoleClaimType = ClaimTypes.Role,

                            ClockSkew = TimeSpan.Zero
                        };
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            // app.UseAuthorization();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();

        }
    }
}