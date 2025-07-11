using FluentValidation;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;

namespace AppAPITecnipesaConnect.Domain.Productos.Validators
{
    public class ProductoValidator : AbstractValidator<ProductoAddDto>
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoValidator(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;

            RuleFor(x => x.Clave)
                .NotEmpty().WithMessage("La clave del producto es requerida")
                .MaximumLength(100).WithMessage("La clave del producto no puede exceder los 100 caracteres")
                .MustAsync(async (clave, cancellation) =>
                {
                    if (string.IsNullOrWhiteSpace(clave))
                        return true; // La validación de NotEmpty se encargará del error
                    
                    return !await _productoRepository.ExisteClaveProductoAsync(clave);
                }).WithMessage("Ya existe un producto con esta clave");

            RuleFor(x => x.Descripcion)
                .NotEmpty().WithMessage("La descripción del producto es requerida")
                .MaximumLength(300).WithMessage("La descripción no puede exceder los 300 caracteres");

            RuleFor(x => x.Tipo_Ordenamiento)
                .NotEmpty().WithMessage("El tipo de indentificador es requerida")
                .MaximumLength(2).WithMessage("El tipo de indentificador no puede exceder los 2 caracteres")
                .Must(tipo => tipo == "NA" || tipo == "LO" || tipo == "NS" || tipo == "FC" || tipo == "MX")
                .WithMessage("El tipo de ordenamiento solo puede ser: NA, LO, NS, FC o MX");

            RuleFor(x => x.Dato1)
                .MaximumLength(100).WithMessage("El Dato 1 no puede exceder los 100 caracteres");

            RuleFor(x => x.Dato2)
                .MaximumLength(100).WithMessage("El Dato 2 no puede exceder los 100 caracteres");

            // Validación de la colección de ordenamientos
            RuleFor(x => x.Ordenamientos)
                .Must(ordenamientos => ordenamientos == null || ordenamientos.Count <= 100)
                .WithMessage("No se pueden agregar más de 100 ordenamientos por producto");

            RuleForEach(x => x.Ordenamientos)
                .SetValidator((producto, ordenamiento) => 
                    new OrdenamientoDtoValidator(_productoRepository, producto.Tipo_Ordenamiento));
        }
    }
} 