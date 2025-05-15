using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Domain.Esperados.Mappers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadosByFolio
{
    public class GetEsperadosByFolioQuery : IGetEsperadosByFolioQuery
    {
        private readonly IEsperadosRepository _esperadosRepository;

        public GetEsperadosByFolioQuery(IEsperadosRepository esperadosRepository)
        {
            _esperadosRepository = esperadosRepository;
        }

        public async Task<List<EsperadoCreateDto>> Execute(string folio)
        {
            var esperados = await _esperadosRepository.GetByFolioAsync(folio);
            return EsperadoMapper.ToDtoList(esperados);
        }
    }
} 