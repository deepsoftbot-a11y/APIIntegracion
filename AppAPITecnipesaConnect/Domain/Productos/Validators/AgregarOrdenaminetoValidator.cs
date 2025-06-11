using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using FluentValidation;
using System;

namespace AppAPITecnipesaConnect.Domain.Productos.Validators
{
    public class AgregarOrdenaminetoValidator: AbstractValidator<AgregarOrdenamientoDto>
    {
        public AgregarOrdenaminetoValidator()
        {
            RuleFor(x => x.Clave)
                .NotEmpty().WithMessage("La clave es requerida")
                .MaximumLength(100).WithMessage("La clave no puede exceder los 100 caracteres");
            RuleFor(x => x.Identificador)
                .NotEmpty().WithMessage("El identificador es requerido")
                .MaximumLength(32).WithMessage("El identificador no puede exceder los 32 caracteres");
            RuleFor(x => x.Lote)
                .MaximumLength(35).WithMessage("El lote no puede exceder los 32 caracteres");
            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrWhiteSpace(caducidad) ||
                    DateTime.TryParseExact(
                        caducidad,
                        "yyyy/MM/dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out _))
                .WithMessage("La fecha de caducidad debe estar vacía o tener el formato 'yyyy/MM/dd'");
            RuleFor(x => x.Numero_Serie)
                .MaximumLength(32).WithMessage("El número de serie no puede exceder los 32 caracteres");
            RuleFor(x => x.Dato1)
                .MaximumLength(100).WithMessage("El Dato 1 no puede exceder los 100 caracteres");
            RuleFor(x => x.Dato2)
                .MaximumLength(100).WithMessage("El Dato 2 no puede exceder los 100 caracteres");
        }

        //protected override bool PreValidate(FluentValidation.ValidationContext<AgregarOrdenamientoDto> context, FluentValidation.Results.ValidationResult result)
        //{
        //    var instance = context.InstanceToValidate;
        //    //if (string.IsNullOrWhiteSpace(instance.Clave))
        //    //{

        //    //}
        //    //if (string.IsNullOrWhiteSpace(instance.Identificador)) { }
        //    ////if (string.IsNullOrWhiteSpace(instance.Tipo_Ordenamiento)) { }
        //    //if (string.IsNullOrWhiteSpace(instance.Lote)) { }
        //    //if (string.IsNullOrWhiteSpace(instance.Caducidad)) 
        //    //{

        //    //}
        //    //if (string.IsNullOrWhiteSpace(instance.Numero_Serie)) { }
        //    //if (string.IsNullOrWhiteSpace(instance.Dato1)) { }
        //    //if (string.IsNullOrWhiteSpace(instance.Dato2)) { }

        //    return base.PreValidate(context, result);
        //}
    }
}