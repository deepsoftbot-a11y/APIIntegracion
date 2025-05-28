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
                .Must(x => x == null || x == 1 || x == 2 || x == 3)
                .WithMessage("El estatus debe ser 1, 2 0 3");
            RuleFor(x => x.Avisador_Acustico)
                .Must(x => x == null || x >= -1)
                .WithMessage("El Avisador acustico debe ser mayor o igual a -1");
            RuleFor(x => x.Ambar)
                .Must(x => x == null || x >= -1)
                .WithMessage("El Ambar debe ser mayor o igual a -1");
            RuleFor(x => x.Rojo)
                .Must(x => x == null || x >= -1)
                .WithMessage("El Rojo debe ser mayor o igual a -1");
            RuleFor(x => x.Verde)
                .Must(x => x == null || x >= -1)
                .WithMessage("El Verde debe ser mayor o igual a -1");
            RuleFor(x => x.Azul)
                .Must(x => x == null || x >= -1)
                .WithMessage("El Azul debe ser mayor o igual a -1");
        }
    }
} 