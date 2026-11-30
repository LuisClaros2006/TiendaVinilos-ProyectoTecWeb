using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;
using VinylStore.Core.DTOs;

namespace VinylStore.Services.Validators
{
    public class InventarioInicialDtoValidator
        : AbstractValidator<InventoryOperationDto>
    {
        public InventarioInicialDtoValidator()
        {
            Include(new OperacionInventarioDtoValidator());

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage(
                    "El inventario inicial debe ser mayor que cero.");
        }
    }
}
