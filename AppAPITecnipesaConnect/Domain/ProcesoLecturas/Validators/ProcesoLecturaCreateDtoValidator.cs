using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using FluentValidation;
using System;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.Validators
{
    public class ProcesoLecturaCreateDtoValidator : AbstractValidator<ProcesoLecturaCreateDto>
    {
        public ProcesoLecturaCreateDtoValidator()
        {
            RuleFor(x => x.ID_Lectura)
                .MaximumLength(20).WithMessage("El campo ID_Lectura no debe exceder los 20 caracteres.");
            RuleFor(x => x.Campo_Libre)
                .MaximumLength(200).WithMessage("El campo Campo_Libre no debe exceder los 200 caracteres.");
            RuleFor(x => x.Instalacion)
                .NotEmpty().WithMessage("El campo Instalacion es obligatorio.")
                .MaximumLength(200).WithMessage("El campo Instalacion no debe exceder los 200 caracteres.");
            RuleFor(x => x.Almacen)
                .MaximumLength(200).WithMessage("El campo Almacen no debe exceder los 200 caracteres.")
                .NotEmpty().WithMessage("El campo Almacen es obligatorio.");
            RuleFor(x => x.Zona)
                .MaximumLength(200).WithMessage("El campo Zona no debe exceder los 200 caracteres.")
                .NotEmpty().WithMessage("El campo Zona es obligatorio.");
            RuleFor(x => x.Tipo_Proceso)
                .Must(x => x == 0 || x == 1 || x == 2)
                .WithMessage("El campo Tipo_Proceso debe ser 0, 1 o 2.");
            RuleFor(x => x.Estatus)
                .Must(x => x == 0 || x == 1 || x == 2)
                .WithMessage("El campo Estatus debe ser 0, 1 o 2.");
        }

        protected override bool PreValidate(FluentValidation.ValidationContext<ProcesoLecturaCreateDto> context, FluentValidation.Results.ValidationResult result)
        {
            var instance = context.InstanceToValidate;
            if (string.IsNullOrWhiteSpace(instance.ID_Lectura))
            {
                // Generar un ID único de máximo 20 caracteres
                instance.ID_Lectura = "LEC" + Guid.NewGuid().ToString("N").Substring(0, 17);
            }

            // Si el estatus es 0 lo reasigna a 1
            if (instance.Estatus == 0)
            {
                instance.Estatus = 1;
            }
            return base.PreValidate(context, result);
        }
    }
} 