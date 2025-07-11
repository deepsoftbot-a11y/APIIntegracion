using MediatR;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class UpdateProductoCommand : IRequest<bool>
    {
        public ProductoAddDto Producto { get; set; }
        public string UsuClave { get; set; }

        public UpdateProductoCommand(ProductoAddDto producto, string usuClave)
        {
            Producto = producto;
            UsuClave = usuClave;
        }
    }
} 