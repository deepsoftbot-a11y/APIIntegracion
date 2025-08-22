using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using FluentValidation;
using System;

namespace AppAPITecnipesaConnect.Domain.Productos.Validators
{
    public class OrdenamientoUpdateDtoValidator : AbstractValidator<OrdenamientoDto>
    {
        private readonly string _tipoOrdenamiento;
        private readonly IProductoRepository _productoRepository;
        private readonly string _productoClave;

        public OrdenamientoUpdateDtoValidator(IProductoRepository productoRepository, string productoClave, string tipoOrdenamiento = null)
        {
            _productoRepository = productoRepository ?? throw new ArgumentNullException(nameof(productoRepository));
            _productoClave = productoClave;
            _tipoOrdenamiento = tipoOrdenamiento;

            RuleFor(x => x.Identificador)
                .NotEmpty().WithMessage("El identificador es requerido")
                .MaximumLength(32).WithMessage("El identificador no puede exceder los 32 caracteres")
                .MustAsync(async (identificador, cancellation) =>
                {
                    if (string.IsNullOrWhiteSpace(identificador))
                        return false; // La validación de NotEmpty se encargará del error
                    
                    // Verificar que el identificador existe para el producto con la misma clave
                    bool existeEnEPC = await _productoRepository.ExisteIdentificadorEnEPCPorProducto(identificador, _productoClave);
                    bool existeEnTID = await _productoRepository.ExisteIdentificadorEnTIDPorProducto(identificador, _productoClave);
                    
                    return existeEnEPC || existeEnTID;
                }).WithMessage("El identificador no existe para este producto");

            // Validaciones condicionales según el tipo de ordenamiento
            ConfigureValidationsByTipoOrdenamiento();
        }

        private void ConfigureValidationsByTipoOrdenamiento()
        {
            // Validaciones de longitud máxima (siempre aplican)
            RuleFor(x => x.Lote)
                .MaximumLength(35).WithMessage("El lote no puede exceder los 35 caracteres");

            RuleFor(x => x.Numero_Serie)
                .MaximumLength(32).WithMessage("El número de serie no puede exceder los 32 caracteres");

            // Validaciones específicas por tipo de ordenamiento

            // Tipo LO: Solo Lote requerido, Caducidad y Numero_Serie vacíos
            RuleFor(x => x.Lote)
                .NotEmpty().WithMessage("El lote es requerido para el tipo de ordenamiento LO")
                .When(x => _tipoOrdenamiento == "LO");

            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrWhiteSpace(caducidad))
                .WithMessage("La fecha de caducidad debe estar vacía para el tipo de ordenamiento LO")
                .When(x => _tipoOrdenamiento == "LO");

            RuleFor(x => x.Numero_Serie)
                .Must(numeroSerie => string.IsNullOrWhiteSpace(numeroSerie))
                .WithMessage("El número de serie debe estar vacío para el tipo de ordenamiento LO")
                .When(x => _tipoOrdenamiento == "LO");

            // Tipo MX: Lote y Caducidad requeridos, Numero_Serie vacío
            RuleFor(x => x.Lote)
                .NotEmpty().WithMessage("El lote es requerido para el tipo de ordenamiento MX")
                .When(x => _tipoOrdenamiento == "MX");

            RuleFor(x => x.Caducidad)
                .NotEmpty().WithMessage("La fecha de caducidad es requerida para el tipo de ordenamiento MX")
                .When(x => _tipoOrdenamiento == "MX");

            RuleFor(x => x.Numero_Serie)
                .Must(numeroSerie => string.IsNullOrWhiteSpace(numeroSerie))
                .WithMessage("El número de serie debe estar vacío para el tipo de ordenamiento MX")
                .When(x => _tipoOrdenamiento == "MX");

            // Tipo FC: Lote y Caducidad requeridos, Numero_Serie vacío
            RuleFor(x => x.Lote)
                .NotEmpty().WithMessage("El lote es requerido para el tipo de ordenamiento FC")
                .When(x => _tipoOrdenamiento == "FC");

            RuleFor(x => x.Caducidad)
                .NotEmpty().WithMessage("La fecha de caducidad es requerida para el tipo de ordenamiento FC")
                .When(x => _tipoOrdenamiento == "FC");

            RuleFor(x => x.Numero_Serie)
                .Must(numeroSerie => string.IsNullOrWhiteSpace(numeroSerie))
                .WithMessage("El número de serie debe estar vacío para el tipo de ordenamiento FC")
                .When(x => _tipoOrdenamiento == "FC");

            // Tipo NA: Lote y Caducidad vacíos, Numero_Serie vacío
            RuleFor(x => x.Lote)
                .Must(lote => string.IsNullOrWhiteSpace(lote))
                .WithMessage("El lote debe estar vacío para el tipo de ordenamiento NA")
                .When(x => _tipoOrdenamiento == "NA");

            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrWhiteSpace(caducidad))
                .WithMessage("La fecha de caducidad debe estar vacía para el tipo de ordenamiento NA")
                .When(x => _tipoOrdenamiento == "NA");

            RuleFor(x => x.Numero_Serie)
                .Must(numeroSerie => string.IsNullOrWhiteSpace(numeroSerie))
                .WithMessage("El número de serie debe estar vacío para el tipo de ordenamiento NA")
                .When(x => _tipoOrdenamiento == "NA");

            // Tipo NS: Lote y Caducidad vacíos, Numero_Serie requerido
            RuleFor(x => x.Lote)
                .Must(lote => string.IsNullOrWhiteSpace(lote))
                .WithMessage("El lote debe estar vacío para el tipo de ordenamiento NS")
                .When(x => _tipoOrdenamiento == "NS");

            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrWhiteSpace(caducidad))
                .WithMessage("La fecha de caducidad debe estar vacía para el tipo de ordenamiento NS")
                .When(x => _tipoOrdenamiento == "NS");

            RuleFor(x => x.Numero_Serie)
                .NotEmpty().WithMessage("El número de serie es requerido para el tipo de ordenamiento NS")
                .When(x => _tipoOrdenamiento == "NS");

            // Validación de formato de fecha para Caducidad (cuando no está vacía)
            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrWhiteSpace(caducidad) ||
                    DateTime.TryParseExact(
                        caducidad,
                        "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out _))
                .WithMessage("La fecha de caducidad debe tener el formato 'yyyy-MM-dd'")
                .When(x => !string.IsNullOrWhiteSpace(x.Caducidad));

            // Validaciones para Dato1 y Dato2 (opcionales en todos los casos)
            RuleFor(x => x.Dato1)
                .MaximumLength(100).WithMessage("El Dato 1 no puede exceder los 100 caracteres");

            RuleFor(x => x.Dato2)
                .MaximumLength(100).WithMessage("El Dato 2 no puede exceder los 100 caracteres");
        }
    }
} 