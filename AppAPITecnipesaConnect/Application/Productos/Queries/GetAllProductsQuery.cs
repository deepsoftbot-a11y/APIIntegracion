using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using MediatR;
using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Application.Productos.Queries
{
    public class GetAllProductsQuery : IRequest<IEnumerable<ProductoDto>> { }
}