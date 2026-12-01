using System;
using System.Collections.Generic;
using System.Text;

using VinylStore.Core.DTOs;
using VinylStore.Core.Interfaces;
using VinylStore.Services.Interfaces;

namespace VinylStore.Services.Services
{
    public class InventoryDapperService
        : IInventoryDapperService
    {
        private readonly IInventoryDapperRepository _repository;

        public InventoryDapperService(
            IInventoryDapperRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<InventoryDapperDto>>
            GetActiveStockAsync(int limit, int minStock)
        {
            if (limit < 1 || limit > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(limit),
                    "El límite debe estar entre 1 y 100.");
            }

            if (minStock < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minStock),
                    "El stock mínimo no puede ser negativo.");
            }

            return await _repository.GetActiveStockAsync(
                limit,
                minStock);
        }
    }
}
