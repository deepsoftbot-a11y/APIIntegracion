using MediatR;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class CreateProductosBulkCommand : IRequest<bool>
    {
        public List<ProductoAddDto> Productos { get; set; }

        public CreateProductosBulkCommand(List<ProductoAddDto> productos)
        {
            Productos = productos;
        }
    }
} 