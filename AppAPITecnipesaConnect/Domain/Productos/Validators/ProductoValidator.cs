using FluentValidation;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;

namespace AppAPITecnipesaConnect.Domain.Productos.Validators
{
    public class ProductoValidator : AbstractValidator<ProductoAddDto>
    {
        public ProductoValidator()
        {
            RuleFor(x => x.Clave)
                .NotEmpty().WithMessage("La clave del producto es requerida")
                .MaximumLength(100).WithMessage("La clave del producto no puede exceder los 50 caracteres");

            RuleFor(x => x.Descripcion)
                .NotEmpty().WithMessage("La descripción del producto es requerida")
                .MaximumLength(300).WithMessage("La descripción no puede exceder los 300 caracteres");

            RuleFor(x => x.Tipo_Ordenamiento)
                .NotEmpty().WithMessage("El tipo de indentificador es requerida")
                .MaximumLength(2).WithMessage("El tipo de indentificador no puede exceder los 2 caracteres");

            RuleFor(x => x.Dato1)
                .MaximumLength(300).WithMessage("El Dato 1 no puede exceder los 300 caracteres");

            RuleFor(x => x.Dato2)
                .MaximumLength(300).WithMessage("El Dato 2 no puede exceder los 300 caracteres");
        }
    }
} 