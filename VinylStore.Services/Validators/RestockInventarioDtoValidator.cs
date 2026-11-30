using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;
using VinylStore.Core.DTOs;

namespace VinylStore.Services.Validators
{
    public class RestockInventarioDtoValidator
        : AbstractValidator<InventoryOperationDto>
    {
        public RestockInventarioDtoValidator()
        {
            Include(new OperacionInventarioDtoValidator());

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage(
                    "La cantidad de reposición debe ser mayor que cero.");
        }
    }
}
