using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using FluentValidation;
using System;

namespace AppAPITecnipesaConnect.Domain.Esperados.Validators
{
    public class EsperadoValidator : AbstractValidator<EsperadoCreateDto>
    {
        public EsperadoValidator()
        {
            RuleFor(x => x.IDLectura)
                .NotEmpty().WithMessage("El ID de lectura es requerido")
                .MaximumLength(20).WithMessage("El ID de lectura no debe exceder los 20 caracteres");

            RuleFor(x => x.Clave)
                .NotEmpty().WithMessage("La clave del producto es requerida")
                .MaximumLength(100).WithMessage("La clave del producto no debe exceder los 100 caracteres");

            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0");

            RuleFor(x => x.Numero_Serie)
                .MaximumLength(100).WithMessage("El número de serie no debe exceder los 100 caracteres");

            RuleFor(x => x.Lote)
                .MaximumLength(100).WithMessage("El lote no debe exceder los 100 caracteres");

            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrEmpty(caducidad) || DateTime.TryParse(caducidad, out DateTime fecha) && fecha <= DateTime.Now)
                .WithMessage("La fecha de caducidad no puede ser futura o debe tener un formato válido");

            RuleFor(x => x.Identificador)
                .MaximumLength(100).WithMessage("El identificador no debe exceder los 100 caracteres");

            RuleFor(x => x.Dato1)
                .MaximumLength(200).WithMessage("El dato 1 no debe exceder los 200 caracteres");

            RuleFor(x => x.Dato2)
                .MaximumLength(200).WithMessage("El dato 2 no debe exceder los 200 caracteres");
        }
    }
} 