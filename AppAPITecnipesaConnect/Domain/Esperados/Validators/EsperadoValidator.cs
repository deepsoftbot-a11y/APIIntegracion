using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using FluentValidation;
using System;

namespace AppAPITecnipesaConnect.Domain.Esperados.Validators
{
    public class EsperadoValidator : AbstractValidator<EsperadoCreateDto>
    {
        private readonly IProcesoLecturasRepository _procesoLecturasRepository;

        public EsperadoValidator(IProcesoLecturasRepository procesoLecturasRepository)
        {
            _procesoLecturasRepository = procesoLecturasRepository ?? throw new ArgumentNullException(nameof(procesoLecturasRepository));

            RuleFor(x => x.ID_Lectura)
                .NotEmpty().WithMessage("El ID de lectura es requerido")
                .MaximumLength(20).WithMessage("El ID de lectura no debe exceder los 20 caracteres")
                .Must((idLectura) =>
                {
                    if (string.IsNullOrEmpty(idLectura))
                        return false;

                    var procesoLectura = _procesoLecturasRepository.ReadByidLectura(idLectura);
                    
                    if (procesoLectura == null)
                        return false;

                    // Verificar que el validador esté activo
                    return procesoLectura.FOL_Validador;
                })
                .WithMessage("El ID de lectura no existe en la base de datos o el validador no está activo");

            RuleFor(x => x.Producto)
                .NotEmpty().WithMessage("La clave del producto es requerida")
                .MaximumLength(100).WithMessage("La clave del producto no debe exceder los 100 caracteres");

            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0");

            RuleFor(x => x.NS)
                .MaximumLength(32).WithMessage("El número de serie no debe exceder los 32 caracteres");

            RuleFor(x => x.Lote)
                .MaximumLength(35).WithMessage("El lote no debe exceder los 35 caracteres");

            RuleFor(x => x.CAD)
                .Must(caducidad => string.IsNullOrEmpty(caducidad) || DateTime.TryParse(caducidad, out DateTime fecha) && fecha <= DateTime.Now)
                .WithMessage("La fecha de caducidad no puede ser futura o debe tener un formato válido");

            RuleFor(x => x.Identificador)
                .MaximumLength(32).WithMessage("El identificador no debe exceder los 32 caracteres");

            RuleFor(x => x.Dato1)
                .MaximumLength(100).WithMessage("El dato 1 no debe exceder los 100 caracteres");

            RuleFor(x => x.Dato2)
                .MaximumLength(100).WithMessage("El dato 2 no debe exceder los 100 caracteres");
        }
    }
} 