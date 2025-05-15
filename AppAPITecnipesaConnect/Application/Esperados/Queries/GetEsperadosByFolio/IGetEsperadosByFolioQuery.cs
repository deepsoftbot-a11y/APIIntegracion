using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadosByFolio
{
    public interface IGetEsperadosByFolioQuery
    {
        Task<List<EsperadoCreateDto>> Execute(string folio);
    }
} 