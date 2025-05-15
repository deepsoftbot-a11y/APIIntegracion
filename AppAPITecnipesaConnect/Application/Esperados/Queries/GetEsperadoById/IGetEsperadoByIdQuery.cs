using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadoById
{
    public interface IGetEsperadoByIdQuery
    {
        Task<EsperadoCreateDto> Execute(int id);
    }
} 