using MediatR;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class UpdateProductoCommand : IRequest<bool>
    {
        public ProductoAddDto Producto { get; set; }

        public UpdateProductoCommand(ProductoAddDto producto)
        {
            Producto = producto;
        }
    }
} 