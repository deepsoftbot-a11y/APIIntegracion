using MediatR;
using System.Collections.Generic;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;

namespace AppAPITecnipesaConnect.Application.Productos.Queries
{
    public class GetAllProductsQuery : IRequest<IEnumerable<ProductoDto>>{}
} 