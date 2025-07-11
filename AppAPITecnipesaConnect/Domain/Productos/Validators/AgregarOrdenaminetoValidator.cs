using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using FluentValidation;
using System;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Domain.Productos.Validators
{
    public class AgregarOrdenaminetoValidator: AbstractValidator<AgregarOrdenamientoDto>
    {
        private readonly IProductoRepository _productoRepository;
        private string _cachedTipoOrdenamiento;
        private string _cachedClave;

        public AgregarOrdenaminetoValidator(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository ?? throw new ArgumentNullException(nameof(productoRepository));

            RuleFor(x => x.Clave)
                .NotEmpty().WithMessage("La clave es requerida")
                .MaximumLength(100).WithMessage("La clave no puede exceder los 100 caracteres")
                .MustAsync(async (clave, cancellation) =>
                {
                    if (string.IsNullOrWhiteSpace(clave))
                        return true; // La validación de NotEmpty se encargará del error
                    
                    return await _productoRepository.ExisteClaveProductoAsync(clave);
                }).WithMessage("La clave del producto no existe en la base de datos");

            RuleFor(x => x.Identificador)
                .NotEmpty().WithMessage("El identificador es requerido")
                .MaximumLength(32).WithMessage("El identificador no puede exceder los 32 caracteres")
                .MustAsync(async (identificador, cancellation) =>
                {
                    if (string.IsNullOrWhiteSpace(identificador))
                        return true; // La validación de NotEmpty se encargará del error
                    
                    // Verificar que el identificador no exista en ninguna de las tablas
                    bool existeEnEPC = await _productoRepository.ExisteIdentificadorEnEPC(identificador);
                    bool existeEnTID = await _productoRepository.ExisteIdentificadorEnTID(identificador);
                    
                    return !existeEnEPC && !existeEnTID;
                }).WithMessage("El identificador ya existe en la base de datos");

            // Configurar validaciones condicionales según el tipo de ordenamiento
            ConfigureValidationsByTipoOrdenamiento();
        }

        private async Task<string> GetTipoOrdenamientoAsync(string clave)
        {
            // Cachear el tipo de ordenamiento para evitar múltiples consultas
            if (_cachedClave != clave)
            {
                _cachedTipoOrdenamiento = await _productoRepository.ObtenerTipoOrdenamientoPorClaveAsync(clave);
                _cachedClave = clave;
            }
            return _cachedTipoOrdenamiento;
        }

        private void ConfigureValidationsByTipoOrdenamiento()
        {
            // Validaciones de longitud máxima (siempre aplican)
            RuleFor(x => x.Lote)
                .MaximumLength(35).WithMessage("El lote no puede exceder los 35 caracteres");

            RuleFor(x => x.Numero_Serie)
                .MaximumLength(32).WithMessage("El número de serie no puede exceder los 32 caracteres");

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

            // Validaciones específicas por tipo de ordenamiento
            // Tipo LO: Solo Lote requerido, Caducidad y Numero_Serie vacíos
            RuleFor(x => x.Lote)
                .NotEmpty().WithMessage("El lote es requerido para el tipo de ordenamiento LO")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "LO";
                });

            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrWhiteSpace(caducidad))
                .WithMessage("La fecha de caducidad debe estar vacía para el tipo de ordenamiento LO")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "LO";
                });

            RuleFor(x => x.Numero_Serie)
                .Must(numeroSerie => string.IsNullOrWhiteSpace(numeroSerie))
                .WithMessage("El número de serie debe estar vacío para el tipo de ordenamiento LO")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "LO";
                });

            // Tipo MX: Lote y Caducidad requeridos, Numero_Serie vacío
            RuleFor(x => x.Lote)
                .NotEmpty().WithMessage("El lote es requerido para el tipo de ordenamiento MX")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "MX";
                });

            RuleFor(x => x.Caducidad)
                .NotEmpty().WithMessage("La fecha de caducidad es requerida para el tipo de ordenamiento MX")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "MX";
                });

            RuleFor(x => x.Numero_Serie)
                .Must(numeroSerie => string.IsNullOrWhiteSpace(numeroSerie))
                .WithMessage("El número de serie debe estar vacío para el tipo de ordenamiento MX")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "MX";
                });

            // Tipo FC: Lote y Caducidad requeridos, Numero_Serie vacío
            RuleFor(x => x.Lote)
                .NotEmpty().WithMessage("El lote es requerido para el tipo de ordenamiento FC")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "FC";
                });

            RuleFor(x => x.Caducidad)
                .NotEmpty().WithMessage("La fecha de caducidad es requerida para el tipo de ordenamiento FC")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "FC";
                });

            RuleFor(x => x.Numero_Serie)
                .Must(numeroSerie => string.IsNullOrWhiteSpace(numeroSerie))
                .WithMessage("El número de serie debe estar vacío para el tipo de ordenamiento FC")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "FC";
                });

            // Tipo NA: Lote y Caducidad vacíos, Numero_Serie vacío
            RuleFor(x => x.Lote)
                .Must(lote => string.IsNullOrWhiteSpace(lote))
                .WithMessage("El lote debe estar vacío para el tipo de ordenamiento NA")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "NA";
                });

            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrWhiteSpace(caducidad))
                .WithMessage("La fecha de caducidad debe estar vacía para el tipo de ordenamiento NA")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "NA";
                });

            RuleFor(x => x.Numero_Serie)
                .Must(numeroSerie => string.IsNullOrWhiteSpace(numeroSerie))
                .WithMessage("El número de serie debe estar vacío para el tipo de ordenamiento NA")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "NA";
                });

            // Tipo NS: Lote y Caducidad vacíos, Numero_Serie requerido
            RuleFor(x => x.Lote)
                .Must(lote => string.IsNullOrWhiteSpace(lote))
                .WithMessage("El lote debe estar vacío para el tipo de ordenamiento NS")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "NS";
                });

            RuleFor(x => x.Caducidad)
                .Must(caducidad => string.IsNullOrWhiteSpace(caducidad))
                .WithMessage("La fecha de caducidad debe estar vacía para el tipo de ordenamiento NS")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "NS";
                });

            RuleFor(x => x.Numero_Serie)
                .NotEmpty().WithMessage("El número de serie es requerido para el tipo de ordenamiento NS")
                .WhenAsync(async (dto, cancellation) => 
                {
                    var tipoOrdenamiento = await GetTipoOrdenamientoAsync(dto.Clave);
                    return tipoOrdenamiento == "NS";
                });
        }
    }
}