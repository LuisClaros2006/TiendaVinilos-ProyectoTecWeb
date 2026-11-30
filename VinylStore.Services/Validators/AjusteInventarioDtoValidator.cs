using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;
using VinylStore.Core.DTOs;

namespace VinylStore.Services.Validators
{
    public class AjusteInventarioDtoValidator
        : AbstractValidator<InventoryOperationDto>
    {
        public AjusteInventarioDtoValidator()
        {
            Include(new OperacionInventarioDtoValidator());

            RuleFor(x => x.Quantity)
                .NotEqual(0)
                .WithMessage(
                    "La cantidad del ajuste no puede ser cero.");
        }
    }
}
