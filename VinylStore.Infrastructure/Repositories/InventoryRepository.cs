using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using VinylStore.Core.Entities;
using VinylStore.Core.Interfaces;
using VinylStore.Infrastructure.Data;

namespace VinylStore.Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly VinylStoreContext _context;

        public InventoryRepository(VinylStoreContext context)
        {
            _context = context;
        }

        // Consultar existencias de todos los vinilos
        public async Task<IEnumerable<Vinyl>> GetAllStockAsync()
        {
            return await _context.Vinyls
                .AsNoTracking()
                .OrderBy(v => v.Id)
                .ToListAsync();
        }

        // Consultar existencias por ID
        public async Task<Vinyl?> GetStockByIdAsync(int vinylId)
        {
            return await _context.Vinyls
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == vinylId);
        }

        // Bloquear la fila antes de modificar existencias
        public async Task<Vinyl?> GetVinylForUpdateAsync(int vinylId)
        {
            if (_context.Database.CurrentTransaction == null)
            {
                throw new InvalidOperationException(
                    "Esta operación requiere una transacción activa.");
            }

            var vinyls = await _context.Vinyls
                .FromSqlInterpolated(
                    $"SELECT * FROM `vinyl` WHERE `id` = {vinylId} FOR UPDATE")
                .AsTracking()
                .ToListAsync();

            return vinyls.FirstOrDefault();
        }

        // Comprobar si un vinilo tiene movimientos anteriores
        public async Task<bool> HasMovementsForVinylAsync(int vinylId)
        {
            return await _context.Inventorymovements
                .AnyAsync(m => m.VinylId == vinylId);
        }

        // Consultar historial general
        public async Task<IEnumerable<Inventorymovement>>
            GetAllMovementsAsync()
        {
            return await _context.Inventorymovements
                .AsNoTracking()
                .OrderByDescending(m => m.Id)
                .ToListAsync();
        }

        // Consultar historial de un vinilo
        public async Task<IEnumerable<Inventorymovement>>
            GetMovementsByVinylIdAsync(int vinylId)
        {
            return await _context.Inventorymovements
                .AsNoTracking()
                .Where(m => m.VinylId == vinylId)
                .OrderByDescending(m => m.Id)
                .ToListAsync();
        }

        // Consultar movimiento específico
        public async Task<Inventorymovement?>
            GetMovementByIdAsync(int id)
        {
            return await _context.Inventorymovements
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
