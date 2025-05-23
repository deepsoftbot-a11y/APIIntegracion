using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using FluentValidation;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.Validators
{
    public class UpdateProcesoLecturaEstatusDtoValidator : AbstractValidator<UpdateProcesoLecturaEstatusDto> 
    {
        public UpdateProcesoLecturaEstatusDtoValidator()
        {
            RuleFor(x => x.ID_Lectura)
                .NotEmpty().WithMessage("El ID de lectura es requerido")
                .MaximumLength(20).WithMessage("El ID de lectura no debe exceder los 20 caracteres");

            RuleFor(x => x.Estado_Lectura)
                .NotEmpty().WithMessage("El estatus es requerido")
                .Must(x => x == 1 || x == 2 || x == 3)
                .WithMessage("El estatus debe ser 1, 2 0 3");
        }
    }
} 