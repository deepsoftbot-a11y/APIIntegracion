using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using FluentValidation;

namespace AppAPITecnipesaConnect.Domain.Productos.Validators
{
    public class ProductoUpdateValidator : AbstractValidator<ProductoUpdateDto>
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoUpdateValidator(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;

            RuleFor(x => x.Clave)
                .NotEmpty().WithMessage("La clave del producto es requerida")
                .MaximumLength(100).WithMessage("La clave del producto no puede exceder los 100 caracteres")
                .MustAsync(async (clave, cancellation) =>
                {
                    if (string.IsNullOrWhiteSpace(clave))
                        return false; // La validación de NotEmpty se encargará del error
                    
                    return await _productoRepository.ExisteClaveProductoAsync(clave);
                }).WithMessage("El producto no existe");

            RuleFor(x => x.Descripcion)
                .NotEmpty().WithMessage("La descripción del producto es requerida")
                .MaximumLength(300).WithMessage("La descripción no puede exceder los 300 caracteres");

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
                    new OrdenamientoUpdateDtoValidator(_productoRepository, producto.Clave, null));
        }
    }
} 