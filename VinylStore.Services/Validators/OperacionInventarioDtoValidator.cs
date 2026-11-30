using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;
using VinylStore.Core.DTOs;

namespace VinylStore.Services.Validators
{
    public class OperacionInventarioDtoValidator
        : AbstractValidator<InventoryOperationDto>
    {
        public OperacionInventarioDtoValidator()
        {
            RuleFor(x => x.VinylId)
                .GreaterThan(0)
                .WithMessage(
                    "Debe seleccionar un vinilo válido.");

            RuleFor(x => x.EmployeeId)
                .GreaterThan(0)
                .WithMessage(
                    "Debe seleccionar un empleado válido.");

            RuleFor(x => x.Reason)
                .Cascade(CascadeMode.Stop)
                .Must(reason =>
                    !string.IsNullOrWhiteSpace(reason))
                .WithMessage(
                    "El motivo del movimiento es obligatorio.")
                .MaximumLength(250)
                .WithMessage(
                    "El motivo no puede superar 250 caracteres.");
        }
    }
}
