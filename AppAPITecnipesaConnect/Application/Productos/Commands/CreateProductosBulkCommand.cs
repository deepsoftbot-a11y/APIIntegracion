using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using MediatR;
using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class CreateProductosBulkCommand : IRequest<bool>
    {
        public List<ProductoAddDto> Productos { get; set; }
        public string UsuClave { get; set; }

        public CreateProductosBulkCommand(List<ProductoAddDto> productos, string usuClave)
        {
            Productos = productos;
            UsuClave = usuClave;
        }
    }
}