using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using MediatR;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class CreateProductoCommand : IRequest<bool>
    {
        public ProductoAddDto Producto { get; set; }
        public string UsuClave { get; set; }

        public CreateProductoCommand(ProductoAddDto producto, string usuClave)
        {
            Producto = producto;
            UsuClave = usuClave;
        }
    }
}